using RWCustom;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

using static ShadowOfRimWorldHealth.RimWorldHealth;

namespace ShadowOfRimWorldHealth;

internal class SlugcatHooks
{
    public static void Apply()
    {
        #region Player
        On.Player.ctor += NewPlayer;
        On.Player.AddFood += PlayerAddFood;
        On.Player.CanIPickThisUp += PlayerCanIPickThisUp;
        On.Player.DeathByBiteMultiplier += PlayerDeathByBiteMultiplier;
        On.Player.GrabUpdate += PlayerGrabUpdate;
        On.Player.GraphicsModuleUpdated += PlayerGraphicsModuleUpdated;
        On.Player.LungUpdate += PlayerLungUpdate;
        On.Player.ObjectEaten += PlayerObjectEaten;
        On.Player.PyroDeath += PlayerPyroDeath;
        On.Player.SubtractFood += PlayerSubtractFood;
        On.Player.ThrownSpear += PlayerThrownSpear;
        On.Player.ThrowObject += PlayerThrowObject;
        On.Player.Update += PlayerUpdate;
        On.Player.UpdateBodyMode += PlayerUpdateBodyMode;
        #endregion

        #region PlayerGraphics
        On.PlayerGraphics.DrawSprites += PlayerGraphicsDrawSprites;
        #endregion

        #region SlugNPCAI
        On.MoreSlugcats.SlugNPCAI.AttackingThreat += SlugNPCAIAttackingThreat;
        On.MoreSlugcats.SlugNPCAI.CanGrabItem += SlugNPCAICanGrabItem;
        On.MoreSlugcats.SlugNPCAI.DecideBehavior += SlugNPCAIDecideBehavior;
        On.MoreSlugcats.SlugNPCAI.Move += SlugNPCAIMove;
        #endregion
    }

    #region Player
    static void NewPlayer(On.Player.orig_ctor orig, Player self, AbstractCreature abstractCreature, World world)
    {
        orig(self, abstractCreature, world);

        if (self.State == null)
        {
            return;
        }

        if (!healthState.TryGetValue(self.State, out RimState state))
        {
            healthState.Add(self.State, new RimState());
            healthState.TryGetValue(self.State, out state);

            int allowedMedicine;

            if (self.State is not MoreSlugcats.PlayerNPCState)
            {
                allowedMedicine = ShadowOfOptions.default_medicine_player.Value switch
                {
                    "No medicine" => -1,
                    "Herbal medicine or worse" => 0,
                    "Industrial medicine or worse" => 1,
                    _ => 2
                };
            }
            else
            {
                allowedMedicine = ShadowOfOptions.default_medicine_neutral.Value switch
                {
                    "No medicine" => -1,
                    "Herbal medicine or worse" => 0,
                    "Industrial medicine or worse" => 1,
                    _ => 2
                };
            }

            if (allowedMedicine != -1)
                state.allowedMedicine = new(4) { allowedMedicine, allowedMedicine, allowedMedicine, allowedMedicine };

            RimHealthState.NewRWHealthState(self, state);
        }

        RimHealthState.UpdateMissingChunks(state, self);

        state.swimForceFac = self.slugcatStats.swimForceFac;

        state.updateCapacities = true;

        RimHealthState.Update(self.State, state);

        if (state.moving == 1 && state.manipulation == 1 && state.consciousState == 0)
        {
            return;
        }

        float tempMoving = state.consciousState == 0 ? state.moving : 0;
        float tempManipulation = state.consciousState == 0 ? state.manipulation : state.manipulation / 2;

        self.slugcatStats.swimForceFac = Mathf.Max(0.05f, state.swimForceFac * (1 + (tempMoving - 1f) * 0.4f) * (1 + (tempManipulation - 1f) * 0.6f));
    }
    static void PlayerAddFood(On.Player.orig_AddFood orig, Player self, int add)
    {
        orig(self, add);

        if (self.State == null || !healthState.TryGetValue(self.State, out RimState state))
        {
            return;
        }

        state.hasEaten = true;
    }
    static bool PlayerCanIPickThisUp(On.Player.orig_CanIPickThisUp orig, Player self, PhysicalObject obj)
    {
        if (self.State == null || !healthState.TryGetValue(self.State, out RimState state) || WorkingArms(state) > 0 || JawCheck(state) && self.grasps[0] == null)
        {
            return orig(self, obj);
        }

        return false;
    }
    static float PlayerDeathByBiteMultiplier(On.Player.orig_DeathByBiteMultiplier orig, Player self)
    {
        if (self.State == null || !healthState.TryGetValue(self.State, out _))
        {
            return orig(self);
        }

        return 1;
    }
    static void PlayerGrabUpdate(On.Player.orig_GrabUpdate orig, Player self, bool eu)
    {
        orig(self, eu);

        if (self.State == null || !healthState.TryGetValue(self.State, out RimState _))
        {
            return;
        }

        //???
    }
    static void PlayerGraphicsModuleUpdated(On.Player.orig_GraphicsModuleUpdated orig, Player self, bool actuallyViewed, bool eu)
    {
        orig(self, actuallyViewed, eu);

        if (self.State == null || !healthState.TryGetValue(self.State, out RimState state) || self.grasps[0] == null || WorkingArms(state) > 0 || !JawCheck(state))
        {
            return;
        }

        Vector2 headPos = self.bodyChunks[0].pos;
        if (self.graphicsModule != null)
        {
            headPos = (self.graphicsModule as PlayerGraphics).head.pos - Custom.DirVec(self.bodyChunks[1].pos, headPos) * 4f + (self.graphicsModule as PlayerGraphics).lookDirection * 4f;
        }

        if (!self.HeavyCarry(self.grasps[0].grabbed) && actuallyViewed)
        {
            self.grasps[0].grabbed.firstChunk.vel = self.bodyChunks[0].vel;
            self.grasps[0].grabbed.firstChunk.MoveFromOutsideMyUpdate(eu, headPos);

            if (self.grasps[0].grabbed is Weapon weapon)
            {
                weapon.setRotation = new Vector2?(Custom.PerpendicularVector(Custom.DirVec(self.bodyChunks[1].pos, headPos) * -1f));
                weapon.rotationSpeed = 0f;
                weapon.ChangeOverlap(true);
            }
        }
        else
        {
            if (!self.HeavyCarry(self.grasps[0].grabbed))
            {
                self.grasps[0].grabbed.firstChunk.pos = headPos;
                self.grasps[0].grabbed.firstChunk.vel = self.mainBodyChunk.vel;
            }
        }
    }
    static void PlayerLungUpdate(On.Player.orig_LungUpdate orig, Player self)
    {
        orig(self);

        if (self.State == null || !healthState.TryGetValue(self.State, out RimState state))
        {
            return;
        }

        RimAirInLungs airInLungs = null;

        foreach (RimAffliction affliction in state.wholeBodyAfflictions)
        {
            if (affliction is RimAirInLungs tempAirInLungs)
            {
                airInLungs = tempAirInLungs;
                break;
            }
        }

        if (self.airInLungs >= 1)
        {
            if (airInLungs != null)
            {
                state.wholeBodyAfflictions.Remove(airInLungs);
            }
        }
        else
        {
            if (airInLungs != null)
            {
                airInLungs.amount = self.airInLungs;
            }
            else
            {
                state.wholeBodyAfflictions.Add(new RimAirInLungs(self.State, null, self.airInLungs));
            }
        }
    }
    static void PlayerObjectEaten(On.Player.orig_ObjectEaten orig, Player self, IPlayerEdible edible)
    {
        orig(self, edible);

        if (self.State == null || !healthState.TryGetValue(self.State, out RimState state) || !ShadowOfOptions.karma_flower.Value || edible is not KarmaFlower || self.room.game.session is StoryGameSession && ShadowOfOptions.karma_flower.Value && !(self.room.game.session as StoryGameSession).saveState.deathPersistentSaveData.reinforcedKarma)
        {
            return;
        }

        KarmaFlowerHeal(self, state);
    }
    static void PlayerPyroDeath(On.Player.orig_PyroDeath orig, Player self)
    {
        orig(self);

        if (self.State == null || !healthState.TryGetValue(self.State, out RimState state))
        {
            return;
        }

        ArtiLungExplosion(self.State, state);
    }
    static void PlayerSubtractFood(On.Player.orig_SubtractFood orig, Player self, int sub)
    {
        orig(self, sub);

        if (self.State == null || !healthState.TryGetValue(self.State, out RimState state) || self.playerState.foodInStomach > 0)
        {
            return;
        }

        state.hasEaten = false;
    }
    static void PlayerThrownSpear(On.Player.orig_ThrownSpear orig, Player self, Spear spear)
    {
        orig(self, spear);

        if (self.State == null || !healthState.TryGetValue(self.State, out RimState state) || state.consciousState == 0)
        {
            return;
        }

        spear.spearDamageBonus /= 2;
    }
    static void PlayerThrowObject(On.Player.orig_ThrowObject orig, Player self, int grasp, bool eu)
    {
        if (self.grasps[grasp].grabbed is not Weapon || self.State == null || !healthState.TryGetValue(self.State, out RimState state) || 
            state.consciousState == 0 || 
            state.consciousState == 3 && ModManager.MSC && self.State is MoreSlugcats.PlayerNPCState && ShadowOfOptions.player_uncon_movement.Value && ShadowOfOptions.downed_combat.Value != "No one" ||
            state.consciousState != 3 && (ShadowOfOptions.downed_combat.Value == "Everyone") || ModManager.MSC && self.State is MoreSlugcats.PlayerNPCState && ShadowOfOptions.downed_combat.Value != "No one")
        {
            orig(self, grasp, eu);
            return;
        }

        if (ModManager.MSC && self.SlugCatClass == MoreSlugcats.MoreSlugcatsEnums.SlugcatStatsName.Gourmand && self.grasps[grasp].grabbed is Spear)
        {
            self.aerobicLevel = 1f;
        }
        else
        {
            self.AerobicIncrease(0.75f);
        }
           
        IntVector2 intVector = new(self.ThrowDirection, 0);
        bool flag = self.input[0].y < 0;
        if (ModManager.MMF && MoreSlugcats.MMF.cfgUpwardsSpearThrow.Value)
        {
            flag = (self.input[0].y != 0);
        }
        if (self.animation == Player.AnimationIndex.Flip && flag && self.input[0].x == 0)
        {
            intVector = new(0, (ModManager.MMF && MoreSlugcats.MMF.cfgUpwardsSpearThrow.Value) ? self.input[0].y : -1);
        }
        if (ModManager.MMF && self.bodyMode == Player.BodyModeIndex.ZeroG && MoreSlugcats.MMF.cfgUpwardsSpearThrow.Value)
        {
            int y = self.input[0].y;
            if (y != 0)
            {
                intVector = new(0, y);
            }
            else
            {
                intVector = new(self.ThrowDirection, 0);
            }
        }

        self.TossObject(grasp, eu);

        self.ThrownSpear(self.grasps[grasp].grabbed as Spear);

        if (self.animation == Player.AnimationIndex.BellySlide && self.rollCounter > 8 && self.rollCounter < 15)
        {
            if (intVector.x == self.rollDirection && self.slugcatStats.throwingSkill > 0)
            {
                self.grasps[grasp].grabbed.firstChunk.vel.x += (float)intVector.x * 15f;
                if ((self.grasps[grasp].grabbed as Weapon).HeavyWeapon)
                {
                    (self.grasps[grasp].grabbed as Weapon).floorBounceFrames = 30;
                    if (self.grasps[grasp].grabbed is Spear)
                    {
                        (self.grasps[grasp].grabbed as Spear).alwaysStickInWalls = true;
                    }
                    self.grasps[grasp].grabbed.firstChunk.goThroughFloors = false;
                    self.grasps[grasp].grabbed.firstChunk.vel.y -= 5f;
                }
                (self.grasps[grasp].grabbed as Weapon).changeDirCounter = 0;
            }
            else if (intVector.x == -self.rollDirection && !self.longBellySlide)
            {
                self.grasps[grasp].grabbed.firstChunk.vel.y += ((self.grasps[grasp].grabbed is Spear) ? 3f : 5f);
                (self.grasps[grasp].grabbed as Weapon).changeDirCounter = 0;
                self.rollCounter = 8;
                self.mainBodyChunk.pos.x += (float)self.rollDirection * 6f;
                self.room.AddObject(new ExplosionSpikes(self.room, self.bodyChunks[1].pos + new Vector2((float)self.rollDirection * -40f, 0f), 6, 5.5f, 4f, 4.5f, 21f, new Color(1f, 1f, 1f, 0.25f)));
                self.bodyChunks[1].pos.x += (float)self.rollDirection * 6f;
                self.bodyChunks[1].pos.y += 17f;
                self.mainBodyChunk.vel.x += (float)self.rollDirection * 16f;
                self.bodyChunks[1].vel.x += (float)self.rollDirection * 16f;
                self.room.PlaySound(SoundID.Slugcat_Rocket_Jump, self.mainBodyChunk, false, 1f, 1f);
                self.exitBellySlideCounter = 0;
                self.longBellySlide = true;
            }
        }
        if (self.animation == Player.AnimationIndex.ClimbOnBeam && ModManager.MMF && MoreSlugcats.MMF.cfgClimbingGrip.Value)
        {
            self.bodyChunks[0].vel += intVector.ToVector2() * 2f;
            self.bodyChunks[1].vel -= intVector.ToVector2() * 8f;
        }
        else
        {
            self.bodyChunks[0].vel += intVector.ToVector2() * 8f;
            self.bodyChunks[1].vel -= intVector.ToVector2() * 4f;
        }
        if (self.graphicsModule != null)
        {
            (self.graphicsModule as PlayerGraphics).ThrowObject(grasp, self.grasps[grasp].grabbed);
        }
        self.Blink(15);

        self.dontGrabStuff = (self.isNPC ? 45 : 15);
        if (self.graphicsModule != null)
        {
            (self.graphicsModule as PlayerGraphics).LookAtObject(self.grasps[grasp].grabbed);
        }
        if (self.grasps[grasp].grabbed is PlayerCarryableItem)
        {
            (self.grasps[grasp].grabbed as PlayerCarryableItem).Forbid();
        }
        self.ReleaseGrasp(grasp);
    }
    static void PlayerUpdate(On.Player.orig_Update orig, Player self, bool eu)
    {
        if (self.State == null || !healthState.TryGetValue(self.State, out RimState state))
        {
            orig(self, eu);
            return;
        }

        if (!LegCheck(state))
        {
            self.standing = false;

            if (self.animation == Player.AnimationIndex.StandOnBeam || self.animation == Player.AnimationIndex.GetUpOnBeam || self.animation == Player.AnimationIndex.GetUpToBeamTip || self.animation == Player.AnimationIndex.BeamTip)
            {
                self.animation = Player.AnimationIndex.ClimbOnBeam;
            }
        }
        if (WorkingArms(state) == 0)
        {
            if (self.animation == Player.AnimationIndex.HangFromBeam || 
                self.animation == Player.AnimationIndex.GetUpOnBeam || 
                self.animation == Player.AnimationIndex.ClimbOnBeam ||
                self.animation == Player.AnimationIndex.GetUpToBeamTip ||
                self.animation == Player.AnimationIndex.HangUnderVerticalBeam ||
                self.animation == Player.AnimationIndex.BeamTip)
            {
                self.animation = Player.AnimationIndex.None;
            }
            else if (self.animation == Player.AnimationIndex.ZeroGPoleGrab)
            {
                self.animation = Player.AnimationIndex.ZeroGSwim;
            }
        }
        else if (WorkingArms(state) == 0 && self.animation == Player.AnimationIndex.ZeroGPoleGrab)
        {
            self.animation = Player.AnimationIndex.ZeroGSwim;
        }

        orig(self, eu);

        if (WorkingArms(state) == 0)
        {
            if (self.grasps.Length > 0 && !JawCheck(state))
            {
                self.grasps[0]?.Release();
            }

            if (self.grasps.Length > 1)
                self.grasps[1]?.Release();
        }
        else if (state.armSetNames.Count > 1)
        {
            if (state.armSet[state.armSetNames[0]].efficiency <= 0 && state.armSet[state.armSetNames[1]].efficiency > 0 && self.grasps[1] == null)
            {
                self.SwitchGrasps(0, 1);

                return;
            }

            for (int i = 0; i < state.armSetNames.Count; i++)
            {
                if (state.armSet[state.armSetNames[i]].efficiency <= 0)
                {
                    self.grasps[i]?.Release();
                }
            }
        }

        if (self.dead)
        {
            return;
        }

        for (int i = 0; i < state.visualBleedAmount.Count; i++)
        {
            List<float> bleedInfo = state.visualBleedAmount[i];

            if (bleedInfo[0] > 0 && self.bodyChunks.Count() >= i)
            {
                bleedInfo[1]--;

                if (bleedInfo[1] <= 0)
                {
                    self.room.AddObject(new RimBloodDrip(self.bodyChunks[i].pos + new Vector2(Random.Range(-self.bodyChunks[i].rad, self.bodyChunks[i].rad), Random.Range(-self.bodyChunks[i].rad, self.bodyChunks[i].rad)), default, false));

                    bleedInfo[1] = Custom.LerpMap(bleedInfo[0], 0, 120, 25, 1);
                }
            }
        }

        if (state.visualDisease[0] > 0)
        {
            state.visualDisease[1]--;

            if (state.visualDisease[1] <= 0)
            {
                Vector2 pos = self.firstChunk.pos;
                if (self.graphicsModule != null)
                {
                    PlayerGraphics playerGraphics = self.graphicsModule as PlayerGraphics;
                    float num = Mathf.Sin(playerGraphics.breath * 3.1415927f * 2f);
                    float num2 = Mathf.Sin(playerGraphics.lastBreath * 3.1415927f * 2f);
                    if (playerGraphics != null && num < num2 && num < 0.5f && num > -0.5f)
                    {
                        Vector2 vector = playerGraphics.lookDirection * 8f;
                        Vector2 b = new(0f, 5f);
                        if (self.bodyMode == Player.BodyModeIndex.Crawl)
                        {
                            vector = playerGraphics.lookDirection * 16f;
                            b.x = (float)self.flipDirection * 20f;
                        }
                        //self.room.AddObject(new MoreSlugcats.ColdRoom.ColdBreath(pos + b + vector, Custom.RNV() * 0.2f + vector * 0.1f + self.firstChunk.vel * 0.25f, UnityEngine.Random.value * 20f + 5f));
                        RimDiseaseCloud sporeCloud = new(pos + b + vector, Custom.RNV() * 0.2f + vector * 0.1f + self.firstChunk.vel * 0.25f, new Color(0.2f, 1f, 0.2f), 1f, null, 20, null, self.abstractPhysicalObject.rippleLayer)
                        {
                            nonToxic = true
                        };
                        self.room.AddObject(sporeCloud);
                    }
                }

                state.visualDisease[1] = Custom.LerpMap(state.visualDisease[0], 0, 100, 25, 1);
            }
        }
    }
    static void PlayerUpdateBodyMode(On.Player.orig_UpdateBodyMode orig, Player self)
    {
        if (self.State == null || !healthState.TryGetValue(self.State, out RimState state) || state.manipulation == 1 && state.moving == 1 && state.consciousState == 0)
        {
            orig(self);
            return;
        }

        float multiplyer;

        if (self.bodyMode == Player.BodyModeIndex.Stand)
        {
            multiplyer = GetPlayerMovementSpeedMultiplier(state, 0f);

            if (multiplyer < 0.5f)
            {
                state.animationOffset++;

                int animationOffsetLimit = multiplyer < 0.3 ? 2 : 1;

                if (state.animationOffset >= animationOffsetLimit)
                {
                    state.animationOffset = 0;
                }
                else
                {
                    self.animationFrame--;
                }
            }
        } //Used to slow down the walking/running animation when walking slowly
        else if (self.bodyMode == Player.BodyModeIndex.Crawl && self.evenUpdate)
        {
            multiplyer = GetPlayerMovementSpeedMultiplier(state, 0.5f);

            if (multiplyer < 0.5f)
            {
                self.animationFrame--;
            }
        } //Used to prevent a fast "humping" motion when crawling slowly

        orig(self);
    }
    #endregion

    #region PlayerGraphics
    static void PlayerGraphicsDrawSprites(On.PlayerGraphics.orig_DrawSprites orig, PlayerGraphics self, RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, float timeStacker, Vector2 camPos)
    {
        orig(self, sLeaser, rCam, timeStacker, camPos);

        if (sLeaser.deleteMeNextFrame || !healthState.TryGetValue(self.player.State, out RimState state))
        {
            return;
        }

        if (WorkingArms(state) == 0)
        {
            sLeaser.sprites[5].isVisible = false;
            sLeaser.sprites[6].isVisible = false;
            sLeaser.sprites[7].isVisible = false;
            sLeaser.sprites[8].isVisible = false;
        }

        if (state.missingBodyChunks.Contains(0))
        {
            sLeaser.sprites[3].isVisible = false;
            sLeaser.sprites[9].isVisible = false;
        }
    }
    #endregion

    #region SlugNPCAI
    static bool SlugNPCAIAttackingThreat(On.MoreSlugcats.SlugNPCAI.orig_AttackingThreat orig, MoreSlugcats.SlugNPCAI self)
    {
        if (self.cat.State != null && healthState.TryGetValue(self.cat.State, out RimState state) && state.consciousState != 0 && ShadowOfOptions.downed_combat.Value != "Everyone")
        {
            return false;
        }

        return orig(self);
    }
    static bool SlugNPCAICanGrabItem(On.MoreSlugcats.SlugNPCAI.orig_CanGrabItem orig, MoreSlugcats.SlugNPCAI self, PhysicalObject obj)
    {
        if (self.cat.State != null && healthState.TryGetValue(self.cat.State, out RimState state) && WorkingArms(state) == 0 && !JawCheck(state))
        {
            return false;
        }

        return orig(self, obj);
    }
    static void SlugNPCAIDecideBehavior(On.MoreSlugcats.SlugNPCAI.orig_DecideBehavior orig, MoreSlugcats.SlugNPCAI self)
    {
        orig(self);

        if (self.creature.controlled || !healthState.TryGetValue(self.cat.State, out RimState state) || state.consciousState == 3)
        {
            return;
        }

        try
        {
            if (state.consciousState != 0)
            {
                if (self.behaviorType == MoreSlugcats.SlugNPCAI.BehaviorType.Attacking && ShadowOfOptions.downed_combat.Value != "Everyone")
                {
                    if (self.friendTracker.friend != null && self.abstractAI.toldToStay == null)
                    {
                        self.behaviorType = MoreSlugcats.SlugNPCAI.BehaviorType.Following;
                    }
                    else
                    {
                        self.behaviorType = MoreSlugcats.SlugNPCAI.BehaviorType.Idle;
                    }
                }
                else if (self.behaviorType == MoreSlugcats.SlugNPCAI.BehaviorType.Attacking)
                {
                    self.behaviorType = MoreSlugcats.SlugNPCAI.BehaviorType.Idle;
                }

                if (ShadowOfOptions.downed_tend.Value != "Everyone")
                {
                    stopTend();

                    return;
                }
            }

            if (self.behaviorType == MoreSlugcats.SlugNPCAI.BehaviorType.BeingHeld || self.behaviorType == MoreSlugcats.SlugNPCAI.BehaviorType.OnHead || self.behaviorType == MoreSlugcats.SlugNPCAI.BehaviorType.Thrown && self.cat.bodyMode == Player.BodyModeIndex.Default)
            {
                stopTend();

                return;
            }

            if (state.onFireMentalBreak > 0)
            {
                self.behaviorType = SlugOnFire;

                stopBehaviour();

                stopTend();

                return;
            }

            if (self.behaviorType == MoreSlugcats.SlugNPCAI.BehaviorType.Attacking || self.behaviorType == MoreSlugcats.SlugNPCAI.BehaviorType.Fleeing)
            {
                stopTend();

                return;
            }

            if (self.behaviorType == SlugTend || self.behaviorType == SlugSelfTend)
            {
                return;
            }

            if (state.onFire)
            {
                self.behaviorType = SlugSelfTend;

                if (state.tendAffliction == burningAffliction)
                {
                    return;
                }

                state.tendTime = 10;
                state.tendTimeMax = state.tendTime;
                state.tendAffliction = burningAffliction;
                return;
            }

            if (!state.wasLastBehaviourTend && Random.value > 0.015f)
            {
                return;
            }

            RimInjury bleeding = null;
            RimDisease diseaseAffliction = null;
            RimInjury untendedAffliction = null;

            foreach (RimBodyPart part in state.bodyParts)
            {
                foreach (RimAffliction baseAffliction in part.afflictions)
                {
                    if (baseAffliction is not RimTendableAffliction affliction)
                    {
                        continue;
                    }

                    if (!affliction.isTended)
                    {
                        if (affliction is RimInjury injury)
                        {
                            if (injury.isBleeding)
                            {
                                if (bleeding != null)
                                {
                                    if (injury.healingDifficulty.bleeding * injury.damage > bleeding.healingDifficulty.bleeding * bleeding.damage)
                                    {
                                        bleeding = injury;
                                    }
                                }
                                else bleeding ??= injury;
                            }
                            else
                            {
                                if (untendedAffliction != null)
                                {
                                    if (injury.damage > untendedAffliction.damage)
                                    {
                                        untendedAffliction = injury;
                                    }
                                }
                                else untendedAffliction ??= injury;

                            }
                        }
                        else if (affliction is RimDisease disease && disease.timeUntilTreatment <= 0)
                        {
                            if (diseaseAffliction != null)
                            {
                                if (disease.severity > diseaseAffliction.severity)
                                {
                                    diseaseAffliction = disease;
                                }
                            }
                            else diseaseAffliction ??= disease;
                        }
                        else
                        {
                            Debug.Log($"{all}ERROR! {affliction} does not belong to any tendable check!");
                            RimWorldHealth.Logger.LogError($"{all}ERROR! {affliction} does not belong to any tendable check!");
                        }
                    }
                    else if (affliction is RimDisease disease && disease.timeUntilTreatment <= 0)
                    {
                        if (diseaseAffliction != null)
                        {
                            if (disease.severity > diseaseAffliction.severity)
                            {
                                diseaseAffliction = disease;
                            }
                        }
                        else diseaseAffliction ??= disease;
                    }
                }
            }

            if (bleeding == null)
            {
                foreach (RimAffliction affliction in state.wholeBodyAfflictions)
                {
                    if (affliction is RimDisease disease && disease.timeUntilTreatment <= 0)
                    {
                        if (diseaseAffliction != null)
                        {
                            if (disease.severity > diseaseAffliction.severity)
                            {
                                diseaseAffliction = disease;
                            }
                        }
                        else diseaseAffliction ??= disease;
                    }
                }
            }

            if (bleeding != null)
            {
                startSelfTend(bleeding);
                return;
            }
            else if (diseaseAffliction != null)
            {
                startSelfTend(diseaseAffliction);
                return;
            }
            else if (untendedAffliction != null)
            {
                startSelfTend(untendedAffliction);
                return;
            }

            if (self.friendTracker.friend != null && !self.friendTracker.friend.dead && self.friendTracker.friend.Stunned && (grabbedByThis(self.friendTracker.friend) || self.friendTracker.friend.grabbedBy.Count == 0) && self.friendTracker.friend.State != null && healthState.TryGetValue(self.friendTracker.friend.State, out RimState otherState))
            {
                if (otherState.onFire)
                {
                    tendOther(self.friendTracker.friend);
                    return;
                }

                foreach (RimBodyPart part in otherState.bodyParts)
                {
                    foreach (RimAffliction baseAffliction in part.afflictions)
                    {
                        if (baseAffliction is not RimTendableAffliction affliction)
                        {
                            continue;
                        }

                        if (!affliction.isTended)
                        {
                            tendOther(self.friendTracker.friend);
                            return;
                        }
                        else if (affliction is RimDisease disease && disease.timeUntilTreatment <= 0)
                        {
                            tendOther(self.friendTracker.friend);
                            return;
                        }
                    }
                }

                foreach (RimAffliction affliction in state.wholeBodyAfflictions)
                {
                    if (affliction is RimDisease disease && disease.timeUntilTreatment <= 0)
                    {
                        tendOther(self.friendTracker.friend);
                        return;
                    }
                }
            }

            if (self.friendTracker.friend != null && self.friendTracker.friend.room != self.cat.room)
            {
                stopTend();

                return;
            }

            Creature tendTarget = null;

            foreach (AbstractCreature abstrCrit in self.creature.Room.creatures)
            {
                if (abstrCrit.realizedCreature == null)
                {
                    continue;
                }

                Creature creature = abstrCrit.realizedCreature;

                if (creature == null || creature.dead || !creature.Stunned || (creature.grabbedBy.Count != 0 && !grabbedByThis(creature)) || creature.State == null || !healthState.TryGetValue(creature.State, out otherState) || (creature is not Player && (creature is not Lizard lizard || lizard.AI == null || lizard.AI.friendTracker.friend == null || lizard.AI.friendTracker.friend is not Player)) || (tendTarget != null && Custom.WorldCoordFloatDist(tendTarget.abstractCreature.pos, self.cat.abstractCreature.pos) > Custom.WorldCoordFloatDist(creature.abstractCreature.pos, self.cat.abstractCreature.pos)))
                {
                    continue;
                }

                if (otherState.onFire)
                {
                    tendTarget = creature;
                    break;
                }

                foreach (RimBodyPart part in otherState.bodyParts)
                {
                    foreach (RimAffliction baseAffliction in part.afflictions)
                    {
                        if (baseAffliction is not RimTendableAffliction affliction)
                        {
                            continue;
                        }

                        if (!affliction.isTended)
                        {
                            tendTarget = creature;
                            break;
                        }
                        else if (affliction is RimDisease disease && disease.timeUntilTreatment <= 0)
                        {
                            tendTarget = creature;
                            break;
                        }
                    }

                    if (tendTarget == creature)
                    {
                        break;
                    }
                }

                foreach (RimAffliction affliction in state.wholeBodyAfflictions)
                {
                    if (tendTarget == creature)
                    {
                        break;
                    }

                    if (affliction is RimDisease disease && disease.timeUntilTreatment <= 0)
                    {
                        tendTarget = creature;
                        break;
                    }
                }
            }

            if (tendTarget == null)
            {
                stopTend();
            }
            else
            {
                tendOther(tendTarget);
            }
        }
        catch (System.Exception e) { RimWorldHealth.Logger.LogError(e); }

        void startSelfTend(RimTendableAffliction affliction)
        {
            stopBehaviour();

            state.wasLastBehaviourTend = true;

            self.behaviorType = SlugSelfTend;

            if (state.tendAffliction == affliction)
            {
                return;
            }

            state.tendTime = Mathf.Round(state.tendTimeBase / RimHealthState.MedicalTendSpeed(state));
            state.tendTimeMax = state.tendTime;
            state.tendAffliction = affliction;
        }

        void tendOther(Creature creature)
        {
            stopBehaviour();

            state.wasLastBehaviourTend = true;

            if (state.tendTarget != null && state.tendTarget != creature)
            {
                foreach (var grasp in self.creature.realizedCreature.grasps)
                {
                    if (grasp != null && grasp.grabbedChunk != null && grasp.grabbedChunk.owner != null && grasp.grabbedChunk.owner == state.tendTarget)
                    {
                        (self.creature.realizedCreature as Player).ReleaseGrasp(grasp.graspUsed);
                    }
                }
            }
            state.tendTarget = creature;

            self.behaviorType = SlugTend;
        }

        void stopTend()
        {
            state.wasLastBehaviourTend = false;

            state.tendAffliction = null;

            if (state.tendTarget != null)
            {
                foreach (var grasp in self.creature.realizedCreature.grasps)
                {
                    if (grasp != null && grasp.grabbedChunk != null && grasp.grabbedChunk.owner != null && grasp.grabbedChunk.owner == state.tendTarget)
                    {
                        (self.creature.realizedCreature as Player).ReleaseGrasp(grasp.graspUsed);
                    }
                }
            }

            state.tendTarget = null;
        }

        bool grabbedByThis(Creature creature)
        {
            foreach (var grabbed in creature.grabbedBy)
            {
                if (grabbed.grabber == self.cat)
                {
                    return true;
                }
            }

            return false;
        }

        void stopBehaviour()
        {
            self.toldToPlay = Mathf.Min(self.toldToPlay, -2000);

            self.playWithItem = false;
            self.nap = false;
            self.foodReaction = 0;

            self.forceJump = 0;
            self.catchDelay = 0;
            self.turnDelay = 0;
        }
    }
    static void SlugNPCAIMove(On.MoreSlugcats.SlugNPCAI.orig_Move orig, MoreSlugcats.SlugNPCAI self)
    {
        orig(self);

        if (!self.creature.controlled || healthTabs.Count < 1 || healthTabs[0] == null || !healthTabs[0].visible || !healthState.TryGetValue(self.cat.State, out _))
        {
            return;
        }

        Player.InputPackage inputPackage = default;

        inputPackage.x = (self.cat.inputWithDiagonals != null) ? self.cat.inputWithDiagonals.Value.x : 0;
        inputPackage.y = (self.cat.inputWithDiagonals != null) ? self.cat.inputWithDiagonals.Value.y : 0;
        inputPackage.jmp = self.cat.inputWithDiagonals != null && self.cat.inputWithDiagonals.Value.jmp;
        inputPackage.mp = self.cat.inputWithDiagonals != null && self.cat.inputWithDiagonals.Value.mp;
        inputPackage.pckp = self.cat.inputWithDiagonals != null && self.cat.inputWithDiagonals.Value.pckp;
        inputPackage.thrw = self.cat.inputWithDiagonals != null && self.cat.inputWithDiagonals.Value.thrw;

        healthTabs[0].input = inputPackage;

        inputPackage.x = 0;
        inputPackage.y = 0;
        inputPackage.jmp = false;
        inputPackage.mp = false;
        inputPackage.pckp = false;
        inputPackage.thrw = false;

        self.cat.input[0] = inputPackage;
    }
    #endregion

    static bool JawCheck(RimState state)
    {
        foreach (RimBodyPart part in state.bodyParts)
        {
            if (part is Jaw jaw)
            {
                return jaw.efficiency > 0;
            }
        }

        return false;
    }

    public static void ArtiLungExplosion(CreatureState self, RimState state)
    {
        foreach (RimBodyPart part in state.bodyParts)
        {
            if (part is Lung && !IsDestroyed(part))
            {
                RimHealthState.Damage(self, state, new RimBomb(), 999999f, 999, part, "Artificer - Explosion", "Artificer");
            }
        }
    }

    public static float GetPlayerMovementSpeedMultiplier(RimState state, float manipulationWeight)
    {
        float tempMoving = state.consciousState == 0 ? state.moving : 0;
        float tempManipulation = state.consciousState == 0 ? state.manipulation : state.manipulation * 0.75f;

        return Mathf.Max(0.05f, (1 + (tempMoving - 1f) * (1 - manipulationWeight)) * (1 + (tempManipulation - 1f) * manipulationWeight));
    }
}