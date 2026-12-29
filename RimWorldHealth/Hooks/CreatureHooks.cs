using RWCustom;
using UnityEngine;

using static ShadowOfRimWorldHealth.RimWorldHealth;

namespace ShadowOfRimWorldHealth;

internal class CreatureHooks
{
    public static void Apply()
    {
        #region AirBreatherCreature
        On.AirBreatherCreature.Update += AirBreatherCreatureUpdate;
        #endregion

        #region Creature
        On.Creature.ctor += NewCreature;
        On.Creature.Abstractize += CreatureAbstractize;
        On.Creature.Update += CreatureUpdate;
        On.Creature.Violence += CreatureViolence;
        #endregion

        #region InsectoidCreature
        On.InsectoidCreature.Update += InsectoidCreatureUpdate;
        #endregion

        #region StaticWorld
        On.StaticWorld.InitStaticWorld += StaticWorldInitStaticWorld;
        #endregion
    }

    #region AirBreatherCreature
    static void AirBreatherCreatureUpdate(On.AirBreatherCreature.orig_Update orig, AirBreatherCreature self, bool eu)
    {
        orig(self, eu);

        if (self.State == null || !healthState.TryGetValue(self.State, out RimState state) || (self is Lizard lizard && lizard.Swimmer))
        {
            return;
        }

        RimAirInLungs airInLungs = null;

        for (int i = 0; i < state.wholeBodyAfflictions.Count; i++)
        {
            if (state.wholeBodyAfflictions[i] is RimAirInLungs tempAirInLungs)
            {
                airInLungs = tempAirInLungs;
                break;
            }
        }

        if (self.lungs >= 1)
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
                airInLungs.amount = Mathf.InverseLerp(-0.5f, 1, self.lungs);
            }
            else
            {
                state.wholeBodyAfflictions.Add(new RimAirInLungs(self.State, null, Mathf.InverseLerp(-0.5f, 1, self.lungs)));
            }
        }
    }
    #endregion

    #region Creature
    static void NewCreature(On.Creature.orig_ctor orig, Creature self, AbstractCreature abstractCreature, World world)
    {
        orig(self, abstractCreature, world);

        if (!healthState.TryGetValue(self.State, out RimState state))
        {
            return;
        }

        if (updatableCreatures.Contains(abstractCreature))
        {
            updatableCreatures.Remove(abstractCreature);
        }

        UpdateAfflictions(self.State, state, cycleTick - state.timeAbstracted);
    }
    static void CreatureAbstractize(On.Creature.orig_Abstractize orig, Creature self)
    {
        if (!healthState.TryGetValue(self.State, out RimState state))
        {
            orig(self);
            return;
        }

        state.timeAbstracted = cycleTick;

        if (IsUpdatable())
        {
            updatableCreatures.Add(self.abstractCreature);
        }

        orig(self);

        bool IsUpdatable()
        {
            foreach (RimBodyPart part in state.bodyParts)
            {
                if (part.afflictions.Count == 0 || IsSubPartDestroyed(state, part))
                {
                    continue;
                }

                foreach (RimAffliction affliction in part.afflictions)
                {
                    if (affliction is not RimInjury injury)
                    {
                        if (affliction is RimDisease disease)
                        {
                            return true;
                        }

                        continue;
                    }

                    if (injury.infectionTimer > 0)
                    {
                        return true;
                    }

                    if (injury is not RimDestroyed && (injury is not RimScar scar || !scar.isRevealed))
                    {
                        return true;
                    }
                }
            }

            return false;
        }
    }
    static void CreatureUpdate(On.Creature.orig_Update orig, Creature self, bool eu)
    {
        orig(self, eu);

        if (!healthState.TryGetValue(self.State, out RimState state))
        {
            return;
        }

        RimHealthState.Update(self.State, state);

        if (state.tendAffliction != null)
        {
            RimState inspectedState = null;

            if (state.tendAffliction != burningAffliction && (state.tendAffliction.state == null || !healthState.TryGetValue(state.tendAffliction.state, out inspectedState)))
            {
                state.tendAffliction = null;
                goto skipTend;
            }

            if (state.tendAffliction == burningAffliction && state.tendTarget != null && healthState.TryGetValue(state.tendTarget.State, out inspectedState)) {}

            inspectedState ??= state;

            state.tendTime--;

            if (state.tendAffliction == burningAffliction)
            {
                if (!inspectedState.onFire)
                {
                    state.tendAffliction = null;
                }
                else if (state.tendTime <= 0)
                {
                    inspectedState.fireSize -= 0.1f;

                    if (inspectedState.fireSize <= 0)
                    {
                        inspectedState.onFire = false;

                        state.tendAffliction = null;
                    }
                    else
                    {
                        state.tendTime = 10;
                        state.tendTimeMax = state.tendTime;
                    }
                }
                goto skipTend;
            }

            if (state.tendAffliction.isTended && (state.tendAffliction is not RimDisease tendedDisease || tendedDisease.timeUntilTreatment > 0))
            {
                state.tendAffliction = null;
            }
            else if (state.tendTime <= 0)
            {
                state.tendAffliction.isTended = true;

                RimHealthState.TendAffliction(state, self.State, state.tendAffliction.state);

                if (state.tendAffliction is RimInjury injury)
                {
                    injury.isBleeding = false;

                    if (injury is RimDestroyed destroyed)
                    {
                        destroyed.isFresh = false;
                    }
                }
                else if (state.tendAffliction is RimDisease disease)
                {
                    disease.timeUntilTreatment = cycleLength * disease.treatmentTimes;
                    disease.totalTendQuality += disease.tendQuality;
                }

                state.tendAffliction = null;

                inspectedState.updateCapacities = true;
            }
        }
        else if (state.tendOperation != null)
        {
            RimState inspectedState = null;
            
            if (state.tendTarget != null && healthState.TryGetValue(state.tendTarget.State, out inspectedState)) { }

            inspectedState ??= state;

            state.tendTime--;

            if (state.tendOperation.isSuspended)
            {
                state.tendOperation = null;
            }
            else if (state.tendTime <= 0)
            {
                inspectedState.operationsList.Remove(state.tendOperation);

                PlayerState playerState = null;

                if (self.State != null && self.State is PlayerState tempState && healthTabs.Count >= tempState.playerNumber && healthTabs[tempState.playerNumber].visible)
                {
                    playerState = tempState;
                    healthTabs[playerState.playerNumber].OperationRemoved();
                }

                CreatureState creatureState = self.abstractCreature.state;

                if (state.tendTarget != null && state.tendTarget.State != null)
                {
                    creatureState = state.tendTarget.State;
                }

                RimBodyPart part = null;

                if (state.tendOperation is RimLimbReplacementOperation limbReplacement)
                {
                    if (limbReplacement.part == null)
                    {
                        goto skipOperation;
                    }

                    part = limbReplacement.part;

                    RimHealthState.SurgicallyAttach(creatureState, inspectedState, limbReplacement);
                }
                else if (state.tendOperation is RimRemoveOperation removeOperation)
                {
                    part = removeOperation.part;

                    RimHealthState.SurgicallyRemove(creatureState, inspectedState, removeOperation.part, removeOperation.name != "Amputate", removeOperation.removedObject);
                }
                else if (state.tendOperation.GetType() == typeof(RimOperation))
                {
                    if (state.tendOperation.name == "Euthanize by Cut")
                    {
                        RimBodyPart neck = null;

                        foreach (RimBodyPart neckPart in inspectedState.bodyParts)
                        {
                            if (neckPart is Neck && !IsDestroyed(neckPart))
                            {
                                neck = neckPart;
                                break;
                            }
                        }

                        if (neck != null)
                            RimHealthState.Damage(creatureState, inspectedState, new RimSurgicalCut(), 1, 0, null);

                        creatureState.Die();
                    }
                    else if (state.tendOperation.name == "Anesthetize")
                    {
                        RimAnesthetic anesthetic = null;

                        foreach (RimAffliction affliction in inspectedState.wholeBodyAfflictions)
                        {
                            if (affliction is RimAnesthetic tempAnesthetic)
                            {
                                anesthetic = tempAnesthetic;
                                break;
                            }
                        }

                        int ticks = Mathf.RoundToInt(Random.Range(cycleLength * 0.75f, cycleLength * 2f)) * 40 * 60;

                        if (anesthetic != null)
                        {
                            if (anesthetic.lastAmount < ticks)
                            {
                                anesthetic.lastAmount = ticks;
                            }

                            anesthetic.amount = anesthetic.lastAmount;
                        }
                        else
                        {
                            inspectedState.wholeBodyAfflictions.Add(new RimAnesthetic(creatureState, null, ticks));
                        }

                        inspectedState.updateCapacities = true;
                    }
                }

            skipOperation:

                state.tendOperation = null;

                if (playerState != null)
                {
                    healthTabs[playerState.playerNumber].OperationFinished(part);
                }

                inspectedState.updateCapacities = true;
            }
        }

    skipTend:

        if (self.Submersion > 0.5f)
        {
            state.onFire = false;
        }

        if (state.onFireMentalBreak > 0)
        {
            state.onFireMentalBreak--;

            if (!state.onFire)
            {
                state.onFireMentalBreak = 0;
            }
        }

        if (state.onFire)
        {
            state.visualFire ??= new(self.room, state, self);

            if (state.lightSource != null)
            {
                state.lightSource.stayAlive = true;
                state.lightSource.setPos = self.mainBodyChunk.pos;
                state.lightSource.setRad = Mathf.Max(Random.Range(35f, 45f), Random.Range(40f, 60f) * state.fireSize);

                state.lightSource.setAlpha = 0.6f;
                state.lightSource.color = Color.red;

                if (state.lightSource.slatedForDeletetion)
                {
                    state.lightSource = null;
                }
            }
            else
            {
                state.lightSource = new(self.mainBodyChunk.pos, false, Color.red, self)
                {
                    requireUpKeep = true
                };
                self.room.AddObject(state.lightSource);
            }
        }
        else if (state.visualFire != null)
        {
            state.visualFire = null;

            for (int k = 0; k < 2; k++)
            {
                Smoke.Smolder smolder = new(self.room, self.mainBodyChunk.pos, self.mainBodyChunk, null);

                if (smolder != null)
                {
                    self.room.AddObject(smolder);
                }
            }
        }
        if (state.visualFire != null)
        {
            state.visualFire.Update(eu);
            if (self.room.ViewedByAnyCamera(self.firstChunk.pos, 300f))
            {
                state.visualFire.RimEmitSmoke();
            }
            if (state.visualFire.Dead)
            {
                state.visualFire = null;
            }
        }
    }
    static void CreatureViolence(On.Creature.orig_Violence orig, Creature self, BodyChunk source, Vector2? directionAndMomentum, BodyChunk hitChunk, PhysicalObject.Appendage.Pos hitAppendage, Creature.DamageType type, float damage, float stunBonus)
    {
        if (hitChunk == null || damage <= 0 || self.State == null || !healthState.TryGetValue(self.State, out RimState state))
        {
            orig(self, source, directionAndMomentum, hitChunk, hitAppendage, type, damage, stunBonus);
            return;
        }

        #region Regular Violence Code
        if (source != null && source.owner is Creature)
        {
            self.SetKillTag((source.owner as Creature).abstractCreature);
        }
        if (directionAndMomentum != null)
        {
            if (hitChunk != null)
            {
                hitChunk.vel += Vector2.ClampMagnitude(directionAndMomentum.Value / hitChunk.mass, 10f);
            }
            else if (hitAppendage != null && self is PhysicalObject.IHaveAppendages)
            {
                (self as PhysicalObject.IHaveAppendages).ApplyForceOnAppendage(hitAppendage, directionAndMomentum.Value);
            }
        }

        float stunFactor = (damage * 30f + stunBonus) / self.Template.baseStunResistance;

        if (type.Index != -1)
        {
            if (self.Template.damageRestistances[type.Index, 1] > 0f)
            {
                stunFactor /= self.Template.damageRestistances[type.Index, 1];
            }
        }

        self.stunDamageType = type;
        self.Stun((int)stunFactor);
        self.stunDamageType = Creature.DamageType.None;
        #endregion

        string attackName;
        string attackerName = "";

        float AP = 0;

        PhysicalObject attacker = source != null && source.owner != null ? source.owner : null;

        switch (attacker)
        {
            case null:

                if (type == null)
                {
                    Debug.Log($"{all}ERROR! CreatureViolence: Both Attacker and Damage Type are null, no damage is done!");
                    RimWorldHealth.Logger.LogError($"{all}ERROR! CreatureViolence: Both Attacker and Damage Type are null, no damage is done!");
                }
                else if (type == Creature.DamageType.Electric)
                {
                    attackName = "Electricity";

                    Override();

                    RimHealthState.Damage(self.State, state, new RimElectricalBurn(), damage, AP, GetHitBodyPart(state, hitChunk), attackName, attackerName);
                }
                else if (type == Creature.DamageType.Explosion)
                {
                    attackName = "Explosion";

                    Override();

                    if (attackerName == "Lightning")
                    {
                        damage = 10;

                        RimHealthState.Damage(self.State, state, new RimFlame(), damage, AP, GetHitBodyPart(state), attackName, attackerName);

                        return;
                    }
                    else if (attackerName == "Flame Jet")
                    {
                        damage = 10;

                        RimHealthState.Damage(self.State, state, new RimFlame(), damage, AP, GetHitBodyPart(state), attackName, attackerName);

                        return;
                    }

                    BombDamage(self.State, state, damage * BombDamageMultiplier(false), attackName);
                }
                else if (type == Creature.DamageType.Stab)
                {
                    attackName = "Stab";

                    Override();

                    RimHealthState.Damage(self.State, state, new RimStab(), damage, AP, GetHitBodyPart(state, hitChunk), attackName, attackerName);
                }
                else if (type == Creature.DamageType.Blunt)
                {
                    attackName = "Blunt";

                    Override();

                    BluntDamage(self.State, state, hitChunk, damage, AP, attackName, attackerName);

                    return;
                }
                else if (type == Creature.DamageType.Bite)
                {
                    attackName = "Bite";

                    Override();

                    RimHealthState.Damage(self.State, state, new RimBite(), damage, AP, GetHitBodyPart(state, hitChunk), attackName, attackerName);
                }
                else if (type == Creature.DamageType.Water)
                {
                    attackName = "Water";

                    Override();

                    BluntDamage(self.State, state, hitChunk, damage, AP, attackName, attackerName);
                }
                else
                {
                    Debug.Log($"{all}ERROR! CreatureViolence: {type} is not a valid Creature.DamageType!");
                    RimWorldHealth.Logger.LogError($"{all}ERROR! CreatureViolence: {type} is not a valid Creature.DamageType!");

                    attackName = "None";

                    Override();

                    BluntDamage(self.State, state, hitChunk, damage, AP, attackName, attackerName);
                }
                break;
            case not Creature:
                if (attacker is Boomerang boomerang)
                {
                    if (boomerang.thrownBy != null)
                    {
                        attackerName = GetCreatureName(boomerang.thrownBy);
                    }
                    attackName = "Boomerang";

                    Override();

                    if (weaponstat.TryGetValue(boomerang.abstractPhysicalObject, out RimWeaponStats weaponState))
                    {
                        damage = weaponState.damage;
                    }
                    else
                    {
                        damage = 1;
                    }

                    BluntDamage(self.State, state, hitChunk, damage, AP, attackName, attackerName);
                }
                else if (attacker is DartMaggot dartMaggot)
                {
                    if (dartMaggot.shotBy != null)
                    {
                        attackerName = GetCreatureName(dartMaggot.shotBy);
                    }
                    attackName = "Dart Maggot";

                    Override();

                    damage = 0.5f;

                    if (weaponstat.TryGetValue(dartMaggot.abstractPhysicalObject, out RimWeaponStats weaponState)) { } //curently not sure if I should add damage stats to the dartmaggot

                    RimHealthState.Damage(self.State, state, new RimStab(), damage, AP, GetHitBodyPart(state, hitChunk), attackName, attackerName, weaponState);
                }
                else if (attacker is JellyFish jellyFish)
                {
                    if (jellyFish.thrownBy != null)
                    {
                        attackerName = GetCreatureName(jellyFish.thrownBy);
                    }
                    attackName = "Jellyfish";

                    Override();

                    damage = 0.5f;

                    RimHealthState.Damage(self.State, state, new RimElectricalBurn(), damage, AP, GetHitBodyPart(state, hitChunk), attackName, attackerName);
                }
                else if (attacker is Pomegranate pomegranate)
                {
                    if (pomegranate.killTagHolder != null)
                    {
                        attackerName = GetCreatureName(pomegranate.killTagHolder);
                    }
                    attackName = "Pomegranate";

                    Override();

                    damage = 25f;

                    AP = 0.5f;

                    BluntDamage(self.State, state, hitChunk, damage, AP, attackName, attackerName);
                }
                else if (attacker is Rock rock)
                {
                    if (rock.thrownBy != null)
                    {
                        attackerName = GetCreatureName(rock.thrownBy);
                    }
                    attackName = "Rock";

                    Override();

                    if (weaponstat.TryGetValue(rock.abstractPhysicalObject, out RimWeaponStats weaponState))
                    {
                        damage = weaponState.damage;
                    }
                    else
                    {
                        damage = 12;
                    }

                    BluntDamage(self.State, state, hitChunk, damage, AP, attackName, attackerName);
                }
                else if (attacker is ScavengerBomb bomb)
                {
                    if (bomb.thrownBy != null)
                    {
                        //attackerName = GetCreatureName(bomb.thrownBy);
                    }
                    //attackName = "Bomb";

                    Override();

                    //BombDamage(self.State, state, damage * BombDamageMultiplier(self.State is HealthState, false), attackName, attackerName);
                }
                else if (attacker is Spear spear)
                {
                    if (spear.thrownBy != null)
                    {
                        attackerName = GetCreatureName(spear.thrownBy);
                    }

                    if (weaponstat.TryGetValue(spear.abstractPhysicalObject, out RimWeaponStats weaponState)) { }

                    if (type == Creature.DamageType.Explosion)
                    {
                        return;
                    }

                    if (weaponState != null)
                    {
                        damage = weaponState.damage;
                        AP = weaponState.AP;
                    }
                    else
                    {
                        damage = 25f; //Taken from RimWorld's Pila
                    }

                    damage *= spear.spearDamageBonus; //if thrown by the non-exhausted Gourmand the damage will be 75

                    if (spear.bugSpear)
                    {
                        attackName = "Fire Spear";

                        Override();

                        RimHealthState.Damage(self.State, state, new RimStab(), damage, AP, GetHitBodyPart(state, hitChunk, null, true), attackName, attackerName, weaponState);

                        RimHealthState.Burn(state);

                        return;
                    }
                    else if (spear is ExplosiveSpear)
                    {
                        attackName = "Explosive Spear";

                        Override();

                        RimHealthState.Damage(self.State, state, new RimStab(), damage, AP, GetHitBodyPart(state, hitChunk, null, true), attackName, attackerName, weaponState);

                        return;
                    }
                    else if (ModManager.MSC && spear is MoreSlugcats.ElectricSpear)
                    {
                        attackName = "Electric Spear";

                        Override();

                        if (type == Creature.DamageType.Electric)
                        {
                            RimHealthState.Damage(self.State, state, new RimElectricalBurn(), 5, AP, GetHitBodyPart(state, hitChunk), attackName, attackerName);
                        }
                        else
                        {
                            RimHealthState.Damage(self.State, state, new RimStab(), damage, AP, GetHitBodyPart(state, hitChunk, null, true), attackName, attackerName, weaponState);
                        }

                        return;
                    }

                    attackName = "Spear";

                    Override();

                    RimHealthState.Damage(self.State, state, new RimStab(), damage, AP, GetHitBodyPart(state, hitChunk, null, true), attackName, attackerName, weaponState);
                }
                else if (ModManager.MSC && attacker is MoreSlugcats.Bullet bullet)
                {
                    if (bullet.thrownBy != null)
                    {
                        attackerName = GetCreatureName(bullet.thrownBy);
                    }

                    damage = 18;

                    AP = 0.27f;

                    if (bullet.abstractBullet.bulletType == JokeRifle.AbstractRifle.AmmoType.Rock)
                    {
                        damage = 5;
                        attackName = "JokeRifle - Rock";
                    }
                    else if (bullet.abstractBullet.bulletType == JokeRifle.AbstractRifle.AmmoType.Light)
                    {
                        damage = 1;
                        attackName = "JokeRifle - Light";
                    }
                    else if (bullet.abstractBullet.bulletType == JokeRifle.AbstractRifle.AmmoType.Ash)
                    {
                        damage = 0.5f;
                        attackName = "JokeRifle - Ash";
                    }
                    else if (bullet.abstractBullet.bulletType == JokeRifle.AbstractRifle.AmmoType.Void)
                    {
                        attackName = "JokeRifle - Void";
                    }
                    else if (bullet.abstractBullet.bulletType == JokeRifle.AbstractRifle.AmmoType.Fruit)
                    {
                        damage = 2;
                        attackName = "JokeRifle - Fruit";
                    }
                    else
                    {
                        attackName = "Bullet";
                    }

                    Override();

                    RimHealthState.Damage(self.State, state, new RimBullet(), damage, AP, GetHitBodyPart(state, hitChunk, null, true), attackName, attackerName);
                }
                else if (ModManager.MSC && attacker is MoreSlugcats.LillyPuck lillyPuck)
                {
                    if (lillyPuck.thrownBy != null)
                    {
                        attackerName = GetCreatureName(lillyPuck.thrownBy);
                    }
                    attackName = "Lilypuck";

                    Override();

                    if (weaponstat.TryGetValue(lillyPuck.abstractPhysicalObject, out RimWeaponStats weaponState))
                    {
                        damage = weaponState.damage;
                    }
                    else
                    {
                        damage = 4;
                    }

                    BluntDamage(self.State, state, hitChunk, damage, AP, attackName, attackerName);
                }
                else
                {
                    Debug.Log($"{all}ERROR! CreatureViolence: {attacker} is not a valid weapon!");
                    RimWorldHealth.Logger.LogError($"{all}ERROR! CreatureViolence: {attacker} is not a valid weapon!");

                    attackName = attacker.ToString();

                    Override();

                    BluntDamage(self.State, state, hitChunk, damage, AP, attackName, attackerName);
                }
                break;
            case BigNeedleWorm:
                attackerName = GetCreatureName((Creature)attacker);
                attackName = $"{attackerName} - Needle";

                Override();

                damage = 25;
                AP = 0.2f;

                RimHealthState.Damage(self.State, state, new RimStab(), damage, AP, GetHitBodyPart(state, hitChunk, null, true), attackName, attackerName);
                break;
            case BigSpider:
                attackerName = GetCreatureName((Creature)attacker);

                attackName = $"{attackerName} - Fangs";

                Override();

                damage = 10;
                AP = 0.1f;

                RimHealthState.Damage(self.State, state, new RimBite(), damage, AP, GetHitBodyPart(state, hitChunk, null, true), attackName, attackerName);
                break;
            case DropBug:
                attackerName = GetCreatureName((Creature)attacker);

                attackName = $"{attackerName} - Mandibles";

                Override();

                damage = 10;
                AP = 0.1f;

                RimHealthState.Damage(self.State, state, new RimBite(), damage, AP, GetHitBodyPart(state, hitChunk, null, true), attackName, attackerName);
                break;
            case EggBug:
                attackerName = GetCreatureName((Creature)attacker);

                attackName = $"{attackerName} - Spine Spikes";

                Override();

                damage = 5;
                AP = 0.1f;

                RimHealthState.Damage(self.State, state, new RimStab(), damage, AP, GetHitBodyPart(state, hitChunk, null, true), attackName, attackerName);
                break;
            case JetFish:
                attackerName = GetCreatureName((Creature)attacker);

                attackName = $"{attackerName} - Head";

                Override();

                damage = 6;

                BluntDamage(self.State, state, hitChunk, damage, AP, attackName, attackerName);
                break;
            case Leech:
                attackerName = GetCreatureName((Creature)attacker);

                attackName = $"{attackerName} - Teeth";

                Override();

                damage = 0.5f;
                AP = 0.1f;

                RimHealthState.Damage(self.State, state, new RimBite(), damage, AP, GetHitBodyPart(state, hitChunk), attackName, attackerName);
                break;
            case Lizard lizard:
                attackerName = GetCreatureName((Creature)attacker);

                if (type == Creature.DamageType.Explosion && damage == 1.5f || type == Creature.DamageType.Electric && damage == 0.1f)
                {
                    attackName = $"{attackerName} - Blizzard Laser";

                    Override();

                    damage = 5f;
                    AP = 0.1f;

                    RimHealthState.Damage(self.State, state, new RimFrostbite(), damage, AP, GetHitBodyPart(state, hitChunk), attackName, attackerName);
                }
                else
                {
                    attackName = $"{attackerName} - Teeth";

                    Override();

                    damage = Custom.LerpMap(lizard.lizardParams.maxMusclePower, 0, 16, 4, 22);

                    AP = 0.33f;

                    RimHealthState.Damage(self.State, state, new RimBite(), damage, AP, GetHitBodyPart(state, hitChunk, null, true), attackName, attackerName);
                }
                break;
            case MirosBird:
                attackerName = GetCreatureName((Creature)attacker);

                attackName = $"{attackerName} - Teeth";

                Override();

                damage = 30;
                AP = 0.5f;

                RimHealthState.Damage(self.State, state, new RimBite(), damage, AP, GetHitBodyPart(state, hitChunk, null, true), attackName, attackerName);
                break;
            case Player:
                attackerName = GetCreatureName((Creature)attacker);

                if (type == Creature.DamageType.Blunt)
                {
                    if (damage == 1)
                    {
                        attackName = attackerName + " - Roll";

                        damage = 3;
                        AP = 0.04f;
                    }
                    else
                    {
                        attackName = attackerName + " - Slam";

                        damage = 10;
                        AP = 0.1f;
                    }

                    Override();

                    BluntDamage(self.State, state, hitChunk, damage, AP, attackName, attackerName);
                }
                else
                {
                    attackName = $"{attackerName} - Teeth";

                    Override();

                    damage = 7;
                    AP = 0.1f;

                    RimHealthState.Damage(self.State, state, new RimBite(), damage, AP, GetHitBodyPart(state, hitChunk, null, true), attackName, attackerName);
                }
                break;
            case SkyWhale:
                attackerName = GetCreatureName((Creature)attacker);

                attackName = attackerName + " - Head";

                Override();

                damage = 10;
                AP = 0.1f;

                BluntDamage(self.State, state, hitChunk, damage, AP, attackName, attackerName);
                break;
            case Vulture:
                attackerName = GetCreatureName((Creature)attacker);

                attackName = $"{attackerName} - Teeth";

                Override();

                damage = 10;
                AP = 0.1f;

                RimHealthState.Damage(self.State, state, new RimBite(), damage, AP, GetHitBodyPart(state, hitChunk, null, true), attackName, attackerName);
                break;
            case MoreSlugcats.StowawayBug:
                attackerName = GetCreatureName((Creature)attacker);

                attackName = $"{attackerName} - Tendril";

                Override();

                damage = 1;
                AP = 0.1f;

                RimHealthState.Damage(self.State, state, new RimStab(), damage, AP, GetHitBodyPart(state, hitChunk, null, true), attackName, attackerName);
                break;
            case Watcher.BoxWorm:
                attackerName = GetCreatureName((Creature)attacker);

                attackName = $"{attackerName} - Steam";

                Override();

                damage = 6;
                AP = 0.1f;

                RimHealthState.Damage(self.State, state, new RimBurn(), damage, AP, GetHitBodyPart(state, hitChunk), attackName, attackerName);
                break;
            case Watcher.DrillCrab:
                attackerName = GetCreatureName((Creature)attacker);

                attackName = $"{attackerName} - Drill";

                Override();

                damage = 7;
                AP = 0.1f;

                CutDamage(self.State, state, hitChunk, damage, AP, attackName, attackerName);
                break;
            case Watcher.Frog:
                attackerName = GetCreatureName((Creature)attacker);

                if (type == Creature.DamageType.Bite)
                {
                    attackName = $"{attackerName} - Tendril";

                    Override();

                    damage = 1;
                    AP = 0.1f;

                    RimHealthState.Damage(self.State, state, new RimStab(), AP, damage, GetHitBodyPart(state, hitChunk), attackName, attackerName);
                }
                else
                {
                    attackName = $"{attackerName} - Head";

                    Override();

                    damage = 0.5f;

                    BluntDamage(self.State, state, hitChunk, damage, AP, attackName, attackerName);
                }
                break;
            case Watcher.Loach:
                attackerName = GetCreatureName((Creature)attacker);

                attackName = $"{attackerName} - Head";

                Override();

                damage = 5;
                AP = 0.1f;

                BluntDamage(self.State, state, hitChunk, damage, AP, attackName, attackerName);
                break;
            case Watcher.Rat:
                attackerName = GetCreatureName((Creature)attacker);

                attackName = $"{attackerName} - Head";

                Override();

                damage = 2f;
                AP = 0.03f;

                BluntDamage(self.State, state, hitChunk, damage, AP, attackName, attackerName);
                break;
            case Watcher.RippleSpider:
                attackerName = GetCreatureName((Creature)attacker);

                attackName = $"{attackerName} - Head";

                Override();

                damage = 1f;

                BluntDamage(self.State, state, hitChunk, damage, AP, attackName, attackerName);
                break;
            default:
                Debug.Log($"{all}ERROR! CreatureViolence: {attacker} is not a valid Creature!");
                RimWorldHealth.Logger.LogError($"{all}ERROR! CreatureViolence: {attacker} is not a valid Creature!");

                if (attacker is not Creature)
                {
                    break;
                }

                attackerName = GetCreatureName((Creature)attacker);

                attackName = $"{attackerName} - Unknown";

                Override();

                BluntDamage(self.State, state, hitChunk, damage, AP, attackName, attackerName);
                break;
        }

        void Override()
        {
            if (state.violenceAttackOverride != "")
            {
                attackName = state.violenceAttackOverride;
                state.violenceAttackOverride = "";
            }
            if (state.violenceAttackerOverride != "")
            {
                attackerName = state.violenceAttackerOverride;
                state.violenceAttackerOverride = "";
            }
        }
    }
    #endregion

    #region InsectoidCreature
    static void InsectoidCreatureUpdate(On.InsectoidCreature.orig_Update orig, InsectoidCreature self, bool eu)
    {
        orig(self, eu);

        if (self.State == null || !healthState.TryGetValue(self.State, out RimState state))
        {
            return;
        }

        SetToxicBuildup(state, self);
    }
    #endregion

    #region StaticWorld
    static void StaticWorldInitStaticWorld(On.StaticWorld.orig_InitStaticWorld orig)
    {
        orig();

        foreach (CreatureTemplate template in StaticWorld.creatureTemplates)
        {
            if (template.IsLizard)
            {
                (template.breedParameters as LizardBreedParams).biteDamageChance = 1;
            }
        }
    }
    #endregion
}