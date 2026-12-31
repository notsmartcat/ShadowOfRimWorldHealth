using System.Collections.Generic;
using UnityEngine;

using static ShadowOfRimWorldHealth.RimWorldHealth;

namespace ShadowOfRimWorldHealth;

public class RimHealthState
{
    public static void NewRWHealthState(Creature self, RimState state)
    {
        state.bodySizeFactor = 1;

        CreatureState creatureState = self.State;

        List<RimBodyPart> bodyParts = BodyPartSet(self);

        bool hasLowerTorso = false;

        foreach (RimBodyPart part in bodyParts)
        {
            if (part is LowerTorso)
            {
                hasLowerTorso = true;
                break;
            }
        }

        foreach (RimBodyPart part in bodyParts)
        {
            if (part.quantity == 2)
            {
                RimBodyPart newPart = null;

                if (part is Eye)
                {
                    newPart = new Eye(creatureState);
                }
                else if (part is Ear)
                {
                    newPart = new Ear(creatureState);
                }

                else if (part is Shoulder)
                {
                    newPart = new Shoulder(creatureState);

                    if (!state.armSetNames.Contains("Right"))
                    {
                        state.armSetNames.Add("Right");
                    }
                    if (!state.armSetNames.Contains("Left"))
                    {
                        state.armSetNames.Add("Left");
                    }

                    if (state.armSet.TryGetValue("Right", out ArmSet rightSet))
                    {
                        rightSet.shoulder = part as Shoulder;
                    }
                    else
                    {
                        state.armSet.Add("Right", new ArmSet() { shoulder = part as Shoulder });
                    }

                    if (state.armSet.TryGetValue("Left", out ArmSet leftSet))
                    {
                        leftSet.shoulder = newPart as Shoulder;
                    }
                    else
                    {
                        state.armSet.Add("Left", new ArmSet() { shoulder = newPart as Shoulder });
                    }
                }
                else if (part is Arm)
                {
                    newPart = new Arm(creatureState);

                    if (state.armSet.TryGetValue("Right", out ArmSet rightSet))
                    {
                        rightSet.arm = part as Arm;
                    }
                    if (state.armSet.TryGetValue("Left", out ArmSet leftSet))
                    {
                        leftSet.arm = newPart as Arm;
                    }
                }
                else if (part is Hand)
                {
                    newPart = new Hand(creatureState);

                    if (state.armSet.TryGetValue("Right", out ArmSet rightSet))
                    {
                        rightSet.hand = part as Hand;
                    }
                    if (state.armSet.TryGetValue("Left", out ArmSet leftSet))
                    {
                        leftSet.hand = newPart as Hand;
                    }
                }

                else if (part is Leg)
                {
                    newPart = new Leg(creatureState);

                    if (!state.legSetNames.Contains("Right"))
                    {
                        state.legSetNames.Add("Right");
                    }
                    if (!state.legSetNames.Contains("Left"))
                    {
                        state.legSetNames.Add("Left");
                    }

                    if (state.legSet.TryGetValue("Right", out LegSet rightSet))
                    {
                        rightSet.leg = part as Leg;
                    }
                    else
                    {
                        state.legSet.Add("Right", new LegSet() { leg = part as Leg });
                    }

                    if (state.legSet.TryGetValue("Left", out LegSet leftSet))
                    {
                        leftSet.leg = newPart as Leg;
                    }
                    else
                    {
                        state.legSet.Add("Left", new LegSet() { leg = newPart as Leg });
                    }
                }
                else if (part is Foot)
                {
                    newPart = BodyPartType(part);

                    if (state.legSet.TryGetValue("Right", out LegSet rightSet))
                    {
                        rightSet.foot = part as Foot;
                    }
                    if (state.legSet.TryGetValue("Left", out LegSet leftSet))
                    {
                        leftSet.foot = newPart as Foot;
                    }
                }

                else if (part is Clavicle)
                {
                    newPart = new Clavicle(creatureState);

                    if (state.armSet.TryGetValue("Right", out ArmSet rightSet))
                    {
                        rightSet.clavicle = part as Clavicle;
                    }
                    if (state.armSet.TryGetValue("Left", out ArmSet leftSet))
                    {
                        leftSet.clavicle = newPart as Clavicle;
                    }
                }
                else if (part is Humerus)
                {
                    newPart = new Humerus(creatureState);

                    if (state.armSet.TryGetValue("Right", out ArmSet rightSet))
                    {
                        rightSet.humerus = part as Humerus;
                    }
                    if (state.armSet.TryGetValue("Left", out ArmSet leftSet))
                    {
                        leftSet.humerus = newPart as Humerus;
                    }
                }
                else if (part is Radius)
                {
                    newPart = new Radius(creatureState);

                    if (state.armSet.TryGetValue("Right", out ArmSet rightSet))
                    {
                        rightSet.radius = part as Radius;
                    }
                    if (state.armSet.TryGetValue("Left", out ArmSet leftSet))
                    {
                        leftSet.radius = newPart as Radius;
                    }
                }

                else if (part is Femur)
                {
                    newPart = new Femur(creatureState);

                    if (state.legSet.TryGetValue("Right", out LegSet rightSet))
                    {
                        rightSet.femur = part as Femur;
                    }
                    if (state.legSet.TryGetValue("Left", out LegSet leftSet))
                    {
                        leftSet.femur = newPart as Femur;
                    }
                }
                else if (part is Tibia)
                {
                    newPart = new Tibia(creatureState);

                    if (state.legSet.TryGetValue("Right", out LegSet rightSet))
                    {
                        rightSet.tibia = part as Tibia;
                    }
                    if (state.legSet.TryGetValue("Left", out LegSet leftSet))
                    {
                        leftSet.tibia = newPart as Tibia;
                    }
                }

                else if (part is Lung)
                {
                    newPart = new Lung(creatureState);
                }
                else if (part is Kidney)
                {
                    newPart = new Kidney(creatureState);
                }

                if (newPart != null)
                {
                    newPart.subName = "Left"; //This will show up first when going through the list of bodyparts, it is left for the Operation list as that starts from left.

                    BodyPartChanges(newPart);

                    state.bodyParts.Add(newPart);
                }

                part.subName = "Right";

                BodyPartChanges(part);

                state.bodyParts.Add(part);
            }
            else if (part is Finger finger)
            {
                Finger oldFinger = finger;

                for (int fingerNumber = 0; fingerNumber < part.quantity / state.armSetNames.Count; fingerNumber++)
                {
                    string name = "";
                    float coverage = 8f;

                    if (part.quantity == 10)
                    {
                        switch (fingerNumber)
                        {
                            case 0:
                                name = "Pinky";
                                coverage = 6f;
                                break;
                            case 1:
                                name = "Ring Finger";
                                coverage = 7f;
                                break;
                            case 2:
                                name = "Middle Finger";
                                coverage = 8f;
                                break;
                            case 3:
                                name = "Index Finger";
                                coverage = 7f;
                                break;
                            case 4:
                                name = "Thumb";
                                coverage = 8f;
                                break;
                        }
                    }
                    else if (part.quantity == 6)
                    {
                        switch (fingerNumber)
                        {
                            case 0:
                                name = "Pinky";
                                coverage = 6f;
                                break;
                            case 1:
                                name = "Middle Finger";
                                coverage = 8f;
                                break;
                            case 2:
                                name = "Thumb";
                                coverage = 8f;
                                break;
                        }
                    }
                    else
                    {
                        name = "Finger " + fingerNumber;
                    }

                    for (int k = 0; k < state.armSetNames.Count; k++)
                    {
                        finger ??= BodyPartType(oldFinger) as Finger;

                        finger.name = name;
                        finger.coverage = coverage;

                        finger.subName = state.armSetNames[k];
                        finger.group.Add(state.armSetNames[k] + "Hand");

                        if (state.armSet.TryGetValue(state.armSetNames[k], out ArmSet set))
                        {
                            set.fingers.Add(finger);
                        }

                        BodyPartChanges(finger);

                        state.bodyParts.Add(finger);

                        finger = null;
                    }
                }
            }
            else if (part is Toe toe)
            {
                Toe oldToe = toe;

                for (int toeNumber = 0; toeNumber < part.quantity / state.legSetNames.Count; toeNumber++)
                {
                    string name = "";
                    float coverage = 8f;

                    if (part.quantity == 10)
                    {
                        switch (toeNumber)
                        {
                            case 0:
                                name = "Little Toe";
                                coverage = 6f;
                                break;
                            case 1:
                                name = "Fourth Toe";
                                coverage = 7f;
                                break;
                            case 2:
                                name = "Middle Toe";
                                coverage = 8f;
                                break;
                            case 3:
                                name = "Second Toe";
                                coverage = 9f;
                                break;
                            case 4:
                                name = "Big Toe";
                                coverage = 9f;
                                break;
                        }
                    }
                    else if (part.quantity == 4)
                    {
                        switch (toeNumber)
                        {
                            case 0:
                                name = "Left Toe";
                                break;
                            case 1:
                                name = "Right Toe";
                                break;
                        }
                    }
                    else
                    {
                        name = "Toe " + toeNumber;
                    }

                    for (int k = 0; k < state.legSetNames.Count; k++)
                    {
                        toe ??= BodyPartType(oldToe) as Toe;

                        toe.name = name;
                        toe.coverage = coverage;

                        toe.subName = state.legSetNames[k];

                        if (state.legSet.TryGetValue(state.legSetNames[k], out LegSet set))
                        {
                            set.toes.Add(toe);
                        }

                        BodyPartChanges(toe);

                        state.bodyParts.Add(toe);

                        toe = null;
                    }
                }
            }
            else
            {
                if (self is Player player && player.SlugCatClass.value == "Spear")
                {
                    if (part is Jaw jaw)
                    {
                        jaw.capacity.Clear();
                        state.eatingBP.Remove(jaw);
                        state.talkingBP.Remove(jaw);
                    }
                    else if (part is Neck neck)
                    {
                        neck.capacity.Remove("Eating");
                        state.eatingBP.Remove(neck);
                        neck.capacity.Remove("Talking");
                        state.talkingBP.Remove(neck);
                    }
                }

                BodyPartChanges(part);

                state.bodyParts.Add(part);

                if (part is Brain brain)
                {
                    state.consciousnessSource = brain;
                }
            }

            foreach (string group in part.group)
            {
                if (!state.clothingArmour.ContainsKey(group))
                {
                    state.clothingArmour[group] = new(3) { 0, 0, 0 };
                }
            }
        }

        for (int i = 0; i < self.bodyChunks.Length; i++)
        {
            List<float> list = new(2)
            {
                0, 0
            };
            state.visualBleedAmount.Add(list);
        }

        foreach (RimBodyPart part in state.bodyParts)
        {
            state.maxHealth += part.maxHealth;

            if (part.capacity.Count == 0 || part is Shoulder || part is Arm || part is Hand || part is Finger || part is Leg || part is Foot || part is Clavicle || part is Humerus || part is Radius || part is Femur || part is Tibia || part is Toe)
            {
                continue;
            }

            if (part.capacity.Contains("Blood Filtration"))
            {
                state.bloodFiltrationBP.Add(part);
            }
            if (part.capacity.Contains("Blood Pumping"))
            {
                state.bloodPumpingBP.Add(part);
            }
            if (part.capacity.Contains("Breathing"))
            {
                state.breathingBP.Add(part);
            }
            if (part.capacity.Contains("Digestion"))
            {
                state.digestionBP.Add(part);
            }
            if (part.capacity.Contains("Eating"))
            {
                state.eatingBP.Add(part);
            }
            if (part.capacity.Contains("Hearing"))
            {
                state.hearingBP.Add(part);
            }
            if (part.capacity.Contains("Manipulation"))
            {
                state.manipulationBP.Add(part);
            }
            if (part.capacity.Contains("Moving"))
            {
                state.movingBP.Add(part);
            }
            if (part.capacity.Contains("Sight"))
            {
                state.sightBP.Add(part);
            }
            if (part.capacity.Contains("Talking"))
            {
                state.talkingBP.Add(part);
            }
        }

        RimBodyPart BodyPartType(RimBodyPart part)
        {
            if (part is Finger)
            {
                part = part switch
                {
                    SlugcatFinger => new SlugcatFinger(creatureState),
                    _ => new Finger(creatureState)
                };

                return part;
            }
            else if (part is Toe)
            {
                part = part switch
                {
                    SlugcatToe => new SlugcatToe(creatureState),
                    _ => new Toe(creatureState)
                };

                return part;
            }
            else if (part is Foot)
            {
                part = part switch
                {
                    SlugcatPaw => new SlugcatPaw(creatureState),
                    _ => new Foot(creatureState)
                };

                return part;
            }

            return part;
        }

        void BodyPartChanges(RimBodyPart part)
        {
            ConnectionChanges();

            if (!hasLowerTorso)
            {
                if (part is UpperTorso)
                {
                    part.name = "Torso";

                    part.group.Remove("upperTorso");
                    part.group.Add("torso");

                    return;
                }
                
                if (part.group.Contains("upperTorso"))
                {
                    part.group.Remove("upperTorso");
                    part.group.Add("torso");
                }
                if (part.group.Contains("lowerTorso"))
                {
                    part.group.Remove("lowerTorso");
                    part.group.Add("torso");
                }
                if (part.subPartOf == "Upper Torso" || part.subPartOf == "Lower Torso")
                {
                    part.subPartOf = "Torso";
                }
            }

            void ConnectionChanges()
            {
                int bodyChunkAmount = self.bodyChunks.Length - 1;

                bool containsLowestConnection = false;

                List<int> tempList = new(part.connectedBodyChunks);

                for (int i = 0; i < tempList.Count; i++)
                {
                    if (tempList[i] == bodyChunkAmount)
                    {
                        containsLowestConnection = true;
                        continue;
                    }

                    if (tempList[i] > bodyChunkAmount)
                    {
                        part.connectedBodyChunks.Remove(tempList[i]);

                        if (!containsLowestConnection)
                        {
                            containsLowestConnection = true;

                            part.connectedBodyChunks.Add(1);
                        }
                    }
                }
            }
        }
    }

    public static void Update(CreatureState self, RimState state)
    {
        if (state.onFire)
        {
            state.fireRate--;

            if (state.fireRate <= 0)
            {
                state.fireRate = 40;

                state.fireSize = Mathf.Min(!self.dead && state.consciousState == 0 ? 1.25f : 2.5f, state.fireSize + 0.125f);

                Damage(self, state, new RimBurn(), 2, 0, GetHitBodyPart(state));

                state.updateCapacities = true;
            }
        }

        if (self.dead)
        {
            goto dead;
        }

        if (state.healingRate > 0)
        {
            state.healingRate--;
        }

        bool heal = state.healingRate <= 0;

        if (heal)
        {
            state.healingRate = state.healingRateTics;
        }

        List<RimInjury> healList = new();

        List<RimAffliction> afflictionList = new(state.wholeBodyAfflictions);

        state.visualDisease[0] = 0;

        foreach (RimAffliction affliction in afflictionList)
        {
            if (affliction is RimDisease disease)
            {
                Disease(disease);
            }
            else if (affliction is RimAilment informational)
            {
                Ailment(informational);
            }
        }

        foreach (RimBodyPart part in state.bodyParts)
        {
            if (part.afflictions.Count == 0 || IsSubPartDestroyed(state, part))
            {
                continue;
            }

            afflictionList = new(part.afflictions);

            foreach (RimAffliction affliction in afflictionList)
            {
                if (affliction is not RimInjury injury)
                {
                    if (affliction is RimDisease disease)
                    {
                        Disease(disease, part);
                    }

                    continue;
                }

                if (injury.infectionTimer > 0)
                {
                    injury.infectionTimer--;

                    if (injury.infectionTimer <= 0)
                    {
                        float infectionChance = injury.healingDifficulty.infectionChance * (injury.isTended ? Mathf.Lerp(0.85f, 0.05f , injury.tendQuality) : 1);

                        if (self.creature.Room != null && self.creature.Room.shelter)
                        {
                            infectionChance *= 0.5f;
                        }

                        float random = Random.value;

                        if (random < infectionChance)
                        {
                            part.afflictions.Add(new RimInfection(self, part));
                        }
                    }
                }

                if (heal && injury is not RimDestroyed && (injury is not RimScar scar || !scar.isRevealed))
                {
                    healList.Add(injury);
                }
            }
        }

        if (healList.Count > 0)
        {
            RimInjury injury = healList[Random.Range(0, healList.Count)];

            float healRate = 8;

            if (injury.isTended)
            {
                healRate += 4;

                healRate += Mathf.Round(injury.tendQuality) * 0.08f;
            }

            injury.damage -= healRate * 0.1f;

            if (injury is RimScar scar)
            {
                if (scar.damage <= scar.scarDamage)
                {
                    scar.damage = scar.scarDamage;
                    scar.isTended = true;
                    scar.isBleeding = false;
                    scar.isRevealed = true;
                }
            }
            else if (injury.damage <= 0)
            {
                injury.part.afflictions.Remove(injury);
                injury.healingDifficulty = null;
                injury.part = null;   
            }

            state.updateCapacities = true;
        }

        float prevbloodLoss = state.bloodLoss;

        if (state.bloodLossPerCycle == 0 && state.bloodLoss > 0)
        {
            state.bloodLoss -= 0.333f / CycleLength();

            if (updateBloodLoss())
            {
                state.updateCapacities = true;
            }
        } //Replenishes 33.3% of blood per cycle if not bleeding
        else if (state.bloodLossPerCycle > 0)
        {
            state.bloodLoss += state.bloodLossPerCycle / 100 / CycleLength();

            if (updateBloodLoss())
            {
                state.updateCapacities = true;
            }
        }

        state.bloodLoss = Mathf.Clamp(state.bloodLoss, 0, 1);

        if (state.bloodLoss == 1)
        {
            Kill(self);
        }

    dead:

        if (state.updateCapacities)
        {
            state.updateCapacities = false;
            UpdateCapacities(state, self);
        }

        void Disease(RimDisease disease, RimBodyPart part = null)
        {
            if (disease.severity >= 1 && !disease.isImmune)
            {
                if(disease.lethal)
                    Kill(self);

                return;
            }

            float prevSeverity = disease.severity;

            if (!disease.isImmune)
            {
                disease.severity += disease.severityGain / CycleLength();

                if (disease.isTended)
                {
                    disease.severity -= disease.treatment * disease.tendQuality / CycleLength();
                }

                disease.immunity += disease.immunityGain * disease.InfectionLuck * ImmunityGainSpeed(self, state) / CycleLength();

                disease.timeUntilTreatment -= 1 / CycleLength();

                if (disease.timeUntilTreatment <= 0 && state.visualDisease[0] < disease.severity)
                {
                    state.visualDisease[0] = disease.severity;
                }

                if (disease.timeUntilTreatment <= -3)
                {
                    disease.isTended = false;
                }
            }
            else
            {
                disease.severity -= disease.severityLoss / CycleLength();
            }

            if (disease.isImmune && disease.severity <= 0)
            {
                if (part == null)
                {
                    state.wholeBodyAfflictions.Remove(disease);
                    state.updateCapacities = true;
                }
                else
                {
                    part.afflictions.Remove(disease);
                    disease.part = null;
                    state.updateCapacities = true;
                }

                return;
            }
            else if (prevSeverity == disease.severity)
            {
                return;
            }

            if (disease is RimFlu && (LessOrGreater(disease.severity, prevSeverity, fluMajor) || LessOrGreater(disease.severity, prevSeverity, fluExtreme)))
            {
                state.updateCapacities = true;
            }
            else if (disease is RimInfection && (LessOrGreater(disease.severity, prevSeverity, infectionMajor) || LessOrGreater(disease.severity, prevSeverity, infectionExtreme) || LessOrGreater(disease.severity, prevSeverity, infectionExtreme2)))
            {
                state.updateCapacities = true;
            }
        }

        void Ailment(RimAilment ailment)
        {
            if (ailment is RimHypothermia hypothermia)
            {
                if (hypothermia.lastAmount == hypothermia.amount)
                {
                    return;
                }
                else if (hypothermia.amount >= 1)
                {
                    if (!self.dead)
                        Kill(self);
                    return;
                }

                if (state.healingRate % 15 == 0 && hypothermia.amount > hypothermiaFrostbite && Random.value < (0.025f * hypothermia.amount))
                {
                    RimBodyPart part = GetFrostbiteHitBodyPart(state);

                    int damage = Mathf.CeilToInt(part.maxHealth * 0.5f);
                    Damage(self, state, new RimFrostbite(), damage, 0, part);
                    state.updateCapacities = true;
                }

                if (LessOrGreater(hypothermia.amount, hypothermia.lastAmount, hypothermiaMinor) || LessOrGreater(hypothermia.amount, hypothermia.lastAmount, hypothermiaSerious) || LessOrGreater(hypothermia.amount, hypothermia.lastAmount, hypothermiaExtreme))
                {
                    state.updateCapacities = true;
                }

                hypothermia.lastAmount = hypothermia.amount;

                RimBodyPart GetFrostbiteHitBodyPart(RimState state)
                {
                    List<RimBodyPart> list = new();
                    RimBodyPart focusedBodyPart = null;

                    for (int i = 0; i < state.bodyParts.Count; i++)
                    {
                        if (IsDestroyed(state.bodyParts[i]) || !ValidBodyPart(state.bodyParts[i]))
                        {
                            continue;
                        }

                        list.Add(state.bodyParts[i]);
                    }

                    if (list.Count > 1)
                    {
                        float chance = 0;

                        for (int i = 0; i < list.Count; i++)
                        {
                            chance += list[i].coverage;
                        }

                        float roll = Random.Range(0f, chance);

                        chance = 0;

                        for (int i = 0; i < list.Count; i++)
                        {
                            chance += list[i].coverage;

                            if (roll <= chance)
                            {
                                focusedBodyPart = list[i];
                                break;
                            }
                        }
                    }
                    else if (list.Count == 1)
                    {
                        focusedBodyPart = list[0];
                    }

                    return focusedBodyPart;

                    bool ValidBodyPart(RimBodyPart part)
                    {
                        if (part is Ear || part is Nose || part is Finger || part is Toe || part is Jaw)
                        {
                            return true;
                        }
                        else if (part is Hand)
                        {
                            for (int i = 0; i < state.armSetNames.Count; i++)
                            {
                                if (state.armSet[state.armSetNames[i]].hand == part)
                                {
                                    float fingerEfficiency = 0;

                                    if (state.armSet[state.armSetNames[i]].fingers.Count != 0)
                                    {
                                        for (int j = 0; j < state.armSet[state.armSetNames[i]].fingers.Count; j++)
                                        {
                                            fingerEfficiency += state.armSet[state.armSetNames[i]].fingers[j].efficiency;
                                        }

                                        fingerEfficiency = (fingerEfficiency * (0.8f / state.armSet[state.armSetNames[i]].fingers.Count)) + 0.2f;
                                    }

                                    if (1 - fingerEfficiency > Random.value)
                                    {
                                        return true;
                                    }
                                    break;
                                }
                            }
                        }
                        else if (part is Foot)
                        {
                            for (int i = 0; i < state.legSetNames.Count; i++)
                            {
                                if (state.legSet[state.legSetNames[i]].foot == part)
                                {
                                    float toeEfficiency = 0;

                                    if (state.legSet[state.legSetNames[i]].toes.Count != 0)
                                    {
                                        for (int j = 0; j < state.legSet[state.legSetNames[i]].toes.Count; j++)
                                        {
                                            toeEfficiency += state.legSet[state.legSetNames[i]].toes[j].efficiency;
                                        }

                                        toeEfficiency = (toeEfficiency * (0.8f / state.legSet[state.legSetNames[i]].toes.Count)) + 0.2f;
                                    }

                                    if (1 - toeEfficiency > Random.value)
                                    {
                                        return true;
                                    }
                                    break;
                                }
                            }
                        }

                        return false;
                    }
                }
            }
            else if (ailment is RimToxicBuildup toxicBuildup)
            {
                if (toxicBuildup.lastAmount == toxicBuildup.amount)
                {
                    return;
                }
                else if(toxicBuildup.amount >= 1)
                {
                    if (!self.dead)
                        Kill(self);
                    return;
                }

                if (LessOrGreater(toxicBuildup.amount, toxicBuildup.lastAmount, toxicBuildupMinor) || LessOrGreater(toxicBuildup.amount, toxicBuildup.lastAmount, toxicBuildupModerate) || LessOrGreater(toxicBuildup.amount, toxicBuildup.lastAmount, toxicBuildupSerious) || LessOrGreater(toxicBuildup.amount, toxicBuildup.lastAmount, toxicBuildupExtreme))
                {
                    state.updateCapacities = true;
                }

                toxicBuildup.lastAmount = toxicBuildup.amount;
            }
            else if (ailment is RimAnesthetic anesthetic)
            {
                float lastAmount = anesthetic.amount;

                anesthetic.amount--;

                if (LessOrGreater(anesthetic.amount, lastAmount, anesthetic.lastAmount - (CycleLength() * 0.25f)) || LessOrGreater(anesthetic.amount, lastAmount, anesthetic.lastAmount - (CycleLength() * 0.5f)))
                {
                    state.updateCapacities = true;
                }

                if (anesthetic.amount <= 0)
                {
                    state.wholeBodyAfflictions.Remove(anesthetic);
                    anesthetic.Remove();

                    state.updateCapacities = true;
                }
            }
        }

        bool LessOrGreater(float severity, float prevSeverity, float value)
        {
            return severity < value && prevSeverity >= value || severity >= value && prevSeverity < value;
        }

        bool updateBloodLoss()
        {
            return LessOrGreater(state.bloodLoss, prevbloodLoss, bloodLossExtreme) || LessOrGreater(state.bloodLoss, prevbloodLoss, bloodLossSevere) || LessOrGreater(state.bloodLoss, prevbloodLoss, bloodLossModerate) || LessOrGreater(state.bloodLoss, prevbloodLoss, bloodLossMinor);
        }
    }

    public static void UpdateCapacities(RimState state, CreatureState self)
    {
        state.capacityAffectingAffliction.Clear();

        float painFactor = 1f;

        float maxConsciousness = -1;

        state.consciousState = 0;

        if (!self.dead)
        {
            state.bloodLossPerCycle = 0;
            state.pain = 0;
            state.consciousness = 0;
            state.moving = 0;
            state.manipulation = 0;
            state.talking = 0;
            state.eating = 0;
            state.sight = 0;
            state.hearing = 0;
            state.breathing = 0;
            state.bloodFiltration = 0;
            state.bloodPumping = 0;
            state.digestion = 0;

            foreach (List<float> floats in state.visualBleedAmount)
            {
                floats[0] = 0;
            }
        }

        List<RimAffliction> afflictionList;

        float totalDamage = 0;

        foreach (RimBodyPart part in state.bodyParts)
        {
            part.health = part.maxHealth;
            if (part.afflictions.Count == 0)
            {
                goto skipAfflictions;
            }
            else if (IsSubPartDestroyed(state, part))
            {
                part.health = 0;
                part.efficiency = 0;

                goto skipAfflictions;
            }

            afflictionList = new(part.afflictions);

            foreach (RimAffliction baseAffliction in afflictionList)
            {
                if (baseAffliction is not RimTendableAffliction affliction)
                {
                    continue;
                }

                if (affliction is RimDestroyed destroyed)
                {
                    part.health = 0;
                    part.efficiency = 0;

                    if (!self.dead && !destroyed.isTended)
                    {
                        float destroyedBloodLoss = destroyed.isBleeding ? destroyed.healingDifficulty.bleeding * destroyed.part.maxHealth * 2 * state.bodySizeFactor * BloodLossMultiplier(part) : 0;

                        foreach (int bodyChunk in destroyed.part.connectedBodyChunks)
                        {
                            state.visualBleedAmount[bodyChunk][0] += destroyedBloodLoss / destroyed.part.connectedBodyChunks.Count;
                        }

                        state.bloodLossPerCycle += destroyedBloodLoss;

                        destroyed.pain = destroyed.part.maxHealth * 2 * destroyed.healingDifficulty.pain / state.bodySizeFactor / 100;
                    }

                    break;
                }

                if (affliction is not RimInjury injury)
                {
                    if (!self.dead && affliction is RimDisease disease)
                    {
                        Disease(disease);
                    }

                    continue;
                }

                part.health -= injury.damage;

                totalDamage += injury.damage;

                if (self.dead)
                {
                    continue;
                }

                if (injury is RimScar scar && scar.isRevealed)
                {
                    if (scar.painCategory == "painful")
                    {
                        scar.pain = scar.scarDamage * 1.5f * injury.healingDifficulty.scarPain / state.bodySizeFactor / 100;
                    }
                    else if (scar.painCategory == "aching")
                    {
                        scar.pain = scar.scarDamage * injury.healingDifficulty.scarPain / state.bodySizeFactor / 100;
                    }
                    else if (scar.painCategory == "itchy")
                    {
                        scar.pain = scar.scarDamage * 0.5f * injury.healingDifficulty.scarPain / state.bodySizeFactor / 100;
                    }
                }
                else
                {
                    affliction.pain = injury.damage * injury.healingDifficulty.pain / state.bodySizeFactor / 100;
                }

                state.pain += affliction.pain;

                float bloodLoss = injury.isBleeding && !injury.isTended ? injury.healingDifficulty.bleeding * injury.damage * state.bodySizeFactor * BloodLossMultiplier(part) : 0;

                foreach (int bodyChunk in injury.part.connectedBodyChunks)
                {
                    state.visualBleedAmount[bodyChunk][0] += bloodLoss / injury.part.connectedBodyChunks.Count;
                }

                state.bloodLossPerCycle += bloodLoss;
            }

        skipAfflictions:

            part.efficiency = Mathf.Max(0, part.health / part.maxHealth);

            if (part.isBionic)
            {
                if (part.afflictions.Count == 0 || part.afflictions[0] is not RimArtificialPartBase artificialPart)
                {
                    part.isBionic = false;
                }
                else
                {
                    part.efficiency *= artificialPart.efficiency;
                }
            }

            if (part.health > 0 && part.health < 1 || part.deathEffect == "" && part.health < 1)
            {
                part.health = 1;
                part.efficiency = 0;
            }
            else if (part is UpperTorso && part.health <= 0)
            {
                part.health = 0;
                part.efficiency = 0;
            }
        }

        if (totalDamage > 150 * state.healthScale)
        {
            Kill(self);

            if (state.onFire)
            {
                DestroyBurn(self);
            }
            return;
        }

        if (self.dead)
        {
            return;
        }

        afflictionList = new(state.wholeBodyAfflictions);

        foreach (RimAffliction affliction in afflictionList)
        {
            if (affliction is RimDisease disease)
            {
                Disease(disease);
            }
            else if (affliction is RimAilment informational)
            {
                Ailment(informational);
            }
        }

        state.pain = Mathf.Clamp(state.pain, 0, 1) * painFactor;

        if (state.pain > state.painShockThreshold && state.consciousState < 2)
        {
            state.consciousState = 2;
        }

        if (state.bloodFiltrationBP.Count > 0)
        {
            float baseEfficiency = SetBaseEfficiency(state.bloodFiltrationBP, "Blood Filtration");
            float offsets = state.bloodFiltration;
            float postFactors = 1;

            state.bloodFiltration = Mathf.Max(0, (baseEfficiency + offsets) * postFactors);
        }
        else
        {
            state.bloodFiltration = 0;
        }

        if (state.bloodPumpingBP.Count > 0)
        {
            float baseEfficiency = SetBaseEfficiency(state.bloodPumpingBP, "Blood Pumping");
            float offsets = state.bloodPumping;
            float postFactors = 1;

            state.bloodPumping = Mathf.Max(0, (baseEfficiency + offsets) * postFactors);
        }
        else
        {
            state.bloodPumping = 0;
        }

        if (state.breathingBP.Count > 0)
        {
            float baseEfficiency = SetBaseEfficiency(state.breathingBP, "Breathing");
            float offsets = state.breathing;
            float postFactors = 1;

            state.breathing = Mathf.Max(0, (baseEfficiency + offsets) * postFactors);
        }
        else
        {
            state.breathing = 0;
        }

        float consciounessOffset = state.consciousness;

        state.consciousness = ((state.consciousnessSource == null ? 1 : state.consciousnessSource.efficiency) * (1 - Mathf.Clamp((state.pain - 0.1f) * 4 / 9, 0, 0.4f)) * Mathf.Min(1, 1 - 0.2f * (1 - state.bloodPumping)) * Mathf.Min(1, 1 - 0.2f * (1 - state.breathing)) * Mathf.Min(1, 1 - 0.1f * (1 - state.bloodFiltration))) + consciounessOffset;

        if (state.bloodLoss >= bloodLossExtreme)
        {
            state.consciousness -= 0.4f;

            maxConsciousness = 0.1f;
        }
        else if (state.bloodLoss >= bloodLossSevere)
        {
            state.consciousness -= 0.4f;
        }
        else if (state.bloodLoss >= bloodLossModerate)
        {
            state.consciousness -= 0.2f;
        }
        else if (state.bloodLoss >= bloodLossMinor)
        {
            state.consciousness -= 0.1f;
        }

        if (maxConsciousness != -1)
        {
            state.consciousness = Mathf.Min(state.consciousness, maxConsciousness);
        }

        state.consciousness = Mathf.Max(state.consciousness, 0);

        if (state.consciousness <= 0 || state.bloodFiltration <= 0 || state.bloodPumping <= 0 || state.breathing <= 0)
        {
            Kill(self);
            return;
        }
        else if (state.consciousness < 0.3f)
        {
            state.consciousState = 3;
        }

        if (self is HealthState healthState)
        {
            healthState.health = Mathf.Clamp(state.consciousness > (1 - state.pain) ? state.consciousness : (1 - state.pain), 0.1f, 1);
        }
        else if (self is PlayerState playerState)
        {
            playerState.permanentDamageTracking = Mathf.Clamp((1 - state.consciousness) > state.pain ? (1 - state.consciousness) : state.pain, 0, 0.9f);
        }

        if (state.digestionBP.Count > 0)
        {
            float baseEfficiency = SetBaseEfficiency(state.digestionBP, "Digestion");
            float offsets = state.digestion;
            float postFactors = 1;

            state.digestion = Mathf.Max(0, (baseEfficiency + offsets) * postFactors);
        }
        else
        {
            state.digestion = 0;
        }

        if (state.eatingBP.Count > 0)
        {
            float baseEfficiency = SetBaseEfficiency(state.eatingBP, "Eating");
            float offsets = state.eating;
            float postFactors = 1;

            state.eating = Mathf.Max(0.1f, ((baseEfficiency * state.consciousness) + offsets) * postFactors);
        }
        else
        {
            state.eating = 1;
        }

        if (state.hearingBP.Count > 0)
        {
            float baseEfficiency = 0;
            float offsets = state.hearing;
            float postFactors = 1;

            if (state.hearingBP.Count == 1)
            {
                baseEfficiency = state.hearingBP[0].efficiency;

                state.hearing = (baseEfficiency + offsets) * postFactors;
            }
            else
            {
                float bestEfficiency = 0;

                foreach (RimBodyPart part in state.hearingBP)
                {
                    baseEfficiency += part.efficiency / (state.hearingBP.Count * 2);

                    if (part.efficiency > bestEfficiency)
                    {
                        bestEfficiency = part.efficiency;
                    }
                }

                baseEfficiency += bestEfficiency / 2;

                state.hearing = Mathf.Max(0, (baseEfficiency + offsets) * postFactors);
            }
        }
        else
        {
            state.hearing = 0;
        }

        if ((state.armSetNames.Count + state.manipulationBP.Count) > 0)
        {
            float baseEfficiency = 0;
            float offsets = state.manipulation;
            float postFactors = 1;
            float otherEfficiency = SetBaseEfficiency(state.manipulationBP, "Manipulation");

            foreach (string setName in state.armSetNames)
            {
                baseEfficiency += state.armSet[setName].Efficiency(state, offsets / state.armSetNames.Count, postFactors, otherEfficiency) / state.armSetNames.Count;
            }

            state.manipulation = Mathf.Max(0, baseEfficiency);
        }
        else
        {
            state.manipulation = 0;
        }

        if ((state.legSetNames.Count + state.movingBP.Count) > 0)
        {
            float baseEfficiency = 0;
            float offsets = state.moving;
            float postFactors = 1;
            float otherEfficiency = SetBaseEfficiency(state.movingBP, "Moving");

            foreach (string setName in state.legSetNames)
            {
                baseEfficiency += state.legSet[setName].Efficiency(state, offsets / state.legSetNames.Count, postFactors, otherEfficiency) / state.legSetNames.Count;
            }

            state.moving = Mathf.Max(0, baseEfficiency);
        }
        else
        {
            state.moving = 0;
        }

        if (state.moving <= 0.15f && state.consciousState < 1)
        {
            state.consciousState = 1;
        }

        if (state.sightBP.Count > 0)
        {
            float baseEfficiency = 0;
            float offsets = state.sight;
            float postFactors = 1;

            if (state.sightBP.Count == 1)
            {
                baseEfficiency = state.sightBP[0].efficiency;

                state.sight = (baseEfficiency + offsets) * postFactors;
            }
            else
            {
                float bestEfficiency = 0;

                foreach (RimBodyPart part in state.sightBP)
                {
                    baseEfficiency += part.efficiency / (state.sightBP.Count * 2);

                    if (part.efficiency > bestEfficiency)
                    {
                        bestEfficiency = part.efficiency;
                    }
                }

                baseEfficiency += bestEfficiency / 2;

                state.sight = Mathf.Max(0, (baseEfficiency + offsets) * postFactors);
            }
        }
        else
        {
            state.sight = 0;
        }

        if (state.talkingBP.Count > 0)
        {
            float baseEfficiency = SetBaseEfficiency(state.talkingBP, "Talking");
            float offsets = state.talking;
            float postFactors = 1;

            state.talking = Mathf.Max(0, ((baseEfficiency * state.consciousness) + offsets) * postFactors);
        }
        else
        {
            state.talking = 0;
        }

        UpdateTemplate();

        if (self.creature == null || self.creature.realizedCreature == null || self.creature.realizedCreature is not Player player)
        {
            return;
        }

        player.slugcatStats.swimForceFac = Mathf.Max(0.05f, state.swimForceFac * SlugcatHooks.GetPlayerMovementSpeedMultiplier(state, 0.6f));

        void Disease(RimDisease disease)
        {
            if (disease is RimFlu)
            {
                state.capacityAffectingAffliction.Add(disease);

                switch (disease.severity)
                {
                    case < fluMajor:
                        state.consciousness -= 0.05f;
                        state.manipulation -= 0.05f;
                        state.breathing -= 0.1f;
                        break;
                    case < fluExtreme:
                        state.consciousness -= 0.1f;
                        state.manipulation -= 0.1f;
                        state.breathing -= 0.15f;
                        break;
                    default:
                        state.pain += 0.05f;

                        state.consciousness -= 0.15f;
                        state.manipulation -= 0.2f;
                        state.breathing -= 0.2f;
                        break;
                }
            }
            else if (disease is RimInfection)
            {
                switch (disease.severity)
                {
                    case < infectionMajor:
                        state.pain += 0.05f;
                        break;
                    case < infectionExtreme:
                        state.pain += 0.08f;
                        break;
                    case < infectionExtreme2:
                        state.pain += 0.12f;

                        state.consciousness -= 0.05f;

                        state.capacityAffectingAffliction.Add(disease);
                        break;
                    default:
                        maxConsciousness = 0.1f;

                        state.pain += 0.85f;

                        state.breathing -= 0.05f;

                        state.capacityAffectingAffliction.Add(disease);
                        break;
                }
            }
        }

        void Ailment(RimAilment ailment)
        {
            if (ailment is RimHypothermia)
            {
                state.capacityAffectingAffliction.Add(ailment);

                switch (ailment.amount)
                {
                    case < hypothermiaMinor:
                        state.consciousness -= 0.05f;
                        state.manipulation -= 0.08f;
                        break;
                    case < hypothermiaSerious:
                        state.consciousness -= 0.1f;
                        state.manipulation -= 0.2f;
                        state.moving -= 0.1f;
                        break;
                    case < hypothermiaExtreme:
                        state.consciousness -= 0.2f;
                        state.manipulation -= 0.5f;
                        state.moving -= 0.3f;

                        state.pain += 0.15f;
                        break;
                    default:
                        maxConsciousness = 0.1f;

                        state.pain += 0.3f;
                        break;
                }
            }
            else if (ailment is RimToxicBuildup)
            {
                state.capacityAffectingAffliction.Add(ailment);

                switch (ailment.amount)
                {
                    case < toxicBuildupMinor:
                        state.consciousness -= 0.05f;
                        break;
                    case < toxicBuildupModerate:
                        state.consciousness -= 0.1f;
                        break;
                    case < toxicBuildupSerious:
                        state.consciousness -= 0.15f;
                        break;
                    case < toxicBuildupExtreme:
                        state.consciousness -= 0.25f;
                        break;
                    default:
                        maxConsciousness = 0.1f;

                        state.consciousness -= 0.25f;
                        break;
                }
            }
            else if (ailment is RimAnesthetic)
            {
                state.capacityAffectingAffliction.Add(ailment);

                if (ailment.amount < ailment.lastAmount - (CycleLength() * 0.5f))
                {
                    painFactor *= 0.95f;

                    maxConsciousness = 0.9f;

                    state.manipulation -= 0.1f;
                    state.moving -= 0.05f;
                }
                else if (ailment.amount < ailment.lastAmount - (CycleLength() * 0.25f) || OptionCheck(ShadowOfOptions.skip_anesthetic_stage.Value, self is PlayerState && self is not MoreSlugcats.PlayerNPCState))
                {
                    painFactor *= 0.8f;

                    maxConsciousness = 0.7f;

                    state.manipulation -= 0.2f;
                    state.moving -= 0.2f;
                    state.talking -= 0.2f;
                    state.digestion -= 0.2f;
                    state.sight -= 0.15f;
                }
                else
                {
                    painFactor *= 0f;

                    maxConsciousness = 0.01f;
                }
            }
        }

        void UpdateTemplate()
        {
            if (WorkingArms(state) == 0 && customTemplates.Contains(self.creature.creatureTemplate) || WorkingArms(state) > 0 && !customTemplates.Contains(self.creature.creatureTemplate))
            {
                return;
            }

            CreatureTemplate creatureTemplate = null;

            if (WorkingArms(state) == 0)
            {
                for (int k = 0; k < customTemplates.Count; k++)
                {
                    if (customTemplates[k].type == self.creature.creatureTemplate.type)
                    {
                        creatureTemplate = customTemplates[k];
                        break;
                    }
                }

                if (creatureTemplate == null)
                {
                    creatureTemplate = new CreatureTemplate(self.creature.creatureTemplate);

                    creatureTemplate.pathingPreferencesTiles[(int)AItile.Accessibility.Climb].legality = PathCost.Legality.IllegalTile;

                    customTemplates.Add(creatureTemplate);
                }
            }
            else
            {
                creatureTemplate = StaticWorld.GetCreatureTemplate(self.creature.creatureTemplate.type);
            }

            self.creature.creatureTemplate = creatureTemplate;

            if (self.creature.abstractAI != null && self.creature.realizedCreature != null && self.creature.realizedCreature.room != null && self.creature.abstractAI.RealAI != null && self.creature.abstractAI.RealAI != null && self.creature.abstractAI.RealAI.pathFinder != null)
                self.creature.abstractAI.RealAI.pathFinder.Reset(self.creature.realizedCreature.room);
        }

        float SetBaseEfficiency(List<RimBodyPart> capacityBP, string capacity)
        {
            float baseEfficiency = 1;

            foreach (RimBodyPart part in capacityBP)
            {
                if (part is Tongue)
                {
                    bool jawIsBionic = false;

                    foreach (RimBodyPart part2 in capacityBP)
                    {
                        if (part2 is Jaw jaw && jaw.isBionic)
                        {
                            jawIsBionic = true;
                            break;
                        }
                    }

                    if (jawIsBionic)
                    {
                        continue;
                    }
                }

                baseEfficiency -= part.capacityImportance[part.capacity.IndexOf(capacity)] * (1 - part.efficiency);

                if (baseEfficiency <= 0)
                {
                    baseEfficiency = 0;
                    break;
                }
            }

            return baseEfficiency;
        }
    }

    public static void Damage(CreatureState self, RimState state, RimDamageType damageType, float damage, float AP, RimBodyPart bodyPart, string attackName = "", string attackerName = "", RimWeaponStats weapon = null)
    {
        #region Armour
        if (damageType.armourCategory != "" && damageType is not RimSurgicalCut)
        {
            List<List<float>> armour = new(1) { bodyPart.armour };

            RimBodyPart focusedArmourPart = bodyPart;

            while (bodyPart.isInternal)
            {
                RimBodyPart lastFocusedPart = focusedArmourPart;

                foreach (RimBodyPart part in state.bodyParts)
                {
                    if (IsSubPartOf(focusedArmourPart, part))
                    {
                        armour.Add(part.armour);

                        if (part.isInternal)
                        {
                            focusedArmourPart = part;
                        }

                        break;
                    }
                }

                if (lastFocusedPart == focusedArmourPart)
                {
                    break;
                }
            }

            foreach (string group in bodyPart.group)
            {
                if (state.clothingArmour.TryGetValue(group, out List<float> clothingArmour))
                {
                    armour.Add(clothingArmour);
                }
            }

            int armourCategory = damageType.category == "Sharp" ? 0 : damageType.category == "Blunt" ? 1 : 2;

            bool armourEffective = false;

            foreach (List<float> armourList in armour)
            {
                float armourRating = armourList[armourCategory] - AP;

                float random = Random.value;

                if (armourRating <= 0 || random > armourRating)
                {
                    continue;
                }

                if (random < armourRating / 2)
                {
                    if (weapon != null)
                    {
                        weapon.wasDeflected = true;
                    }

                    damage = 0;

                    break;
                } //deflects harmlessly
                else
                {
                    damage /= 2;
                    armourEffective = true;
                }
            }

            if (damage <= 0)
            {
                return;
            }

            if (armourEffective && damageType.category == "Sharp")
            {
                damageType = new RimBlunt();
            }
        }
        #endregion

        RimBodyPart focusedBodyPart = bodyPart;

        float health = focusedBodyPart.health;
        health -= damage;

        float extraDamage = 0f;

        OverkillPrevention();

        if (damage <= 0f)
        {
            return;
        }

        if (damageType is RimFlame)
        {
            Burn(state);
        }

        if (health <= 0f)
        {
            if (ShadowOfOptions.debug_logs.Value)
                Debug.Log($"{all}{self.creature}'s {focusedBodyPart.name} was destroyed");

            DestroyBodyPart(self, state, damageType, focusedBodyPart, attackName, attackerName, weapon);

            extraDamage = health * -1;
            damage = 0;
        }
        else
        {
            if (ShadowOfOptions.debug_logs.Value && damageType is not RimBurn)
                Debug.Log($"{all}{self.creature}'s {focusedBodyPart.name} was damaged for {damage}");

            focusedBodyPart.afflictions.Add(Scar(self, damageType, damage, focusedBodyPart, attackName, attackerName));
            focusedBodyPart.health = health;
        }

        while (extraDamage > 0 || damage > 0)
        {
            bool bodypartHit = false;

            if (focusedBodyPart.isInternal && focusedBodyPart.subPartOf != "" && (damageType is not RimCut || !focusedBodyPart.isSolid))
            {
                foreach (RimBodyPart part in state.bodyParts)
                {
                    if (IsSubPartOf(focusedBodyPart, part))
                    {
                        focusedBodyPart = part;

                        if (damageType is RimBlunt && !focusedBodyPart.isInternal)
                        {
                            break;
                        }

                        health = focusedBodyPart.health;
                        health -= damage + extraDamage;

                        OverkillPrevention();

                        float tempDamage = damage + extraDamage;

                        if (health <= 0f)
                        {
                            if (ShadowOfOptions.debug_logs.Value)
                                Debug.Log($"{all}{self.creature}'s extra bodypart {focusedBodyPart} was destroyed");

                            DestroyBodyPart(self, state, damageType, focusedBodyPart, attackName, attackerName, weapon);
                            extraDamage = health * -1;
                            damage = 0;
                        }
                        else
                        {
                            if (ShadowOfOptions.debug_logs.Value && damageType is not RimBurn)
                                Debug.Log($"{all}{self.creature}'s extra bodypart {focusedBodyPart} was damaged for {tempDamage}");

                            extraDamage = 0f;

                            focusedBodyPart.afflictions.Add(Scar(self, damageType, tempDamage, focusedBodyPart, attackName, attackerName));
                            focusedBodyPart.health = health;
                        }

                        bodypartHit = true;

                        break;
                    }
                }
            }
            else if (extraDamage > 0 && damageType is RimBomb && BombDestroyBodyparts() || attackName == "Big Jellyfish - Electricity")
            {
                foreach (RimBodyPart part in state.bodyParts)
                {
                    if (IsSubPartOf(focusedBodyPart, part))
                    {
                        focusedBodyPart = part;

                        health = focusedBodyPart.health;
                        health -= damage + extraDamage;

                        OverkillPrevention();

                        float tempDamage = damage + extraDamage;

                        if (health <= 0f)
                        {
                            if (ShadowOfOptions.debug_logs.Value)
                                Debug.Log($"{all}{self.creature}'s extra bodypart {focusedBodyPart} was destroyed");

                            DestroyBodyPart(self, state, damageType, focusedBodyPart, attackName, attackerName, weapon);
                            extraDamage = health * -1;
                            damage = 0;

                            focusedBodyPart.health = 0;
                        }
                        else
                        {
                            if (ShadowOfOptions.debug_logs.Value && damageType is not RimBurn)
                                Debug.Log($"{all}{self.creature}'s extra bodypart {focusedBodyPart} was damaged for {tempDamage}");

                            extraDamage = 0f;

                            focusedBodyPart.afflictions.Add(Scar(self, damageType, tempDamage, focusedBodyPart, attackName, attackerName));
                            focusedBodyPart.health = health;
                        }

                        bodypartHit = true;

                        break;
                    }
                }
            }
            else if (extraDamage > 0 && damageType is RimSuperBomb)
            {
                foreach (RimBodyPart part in state.bodyParts)
                {
                    if (IsSubPartOf(focusedBodyPart, part))
                    {
                        focusedBodyPart = part;

                        health = focusedBodyPart.health;
                        health -= damage + extraDamage;

                        OverkillPrevention();

                        float tempDamage = damage + extraDamage;

                        if (health <= 0f)
                        {
                            if (ShadowOfOptions.debug_logs.Value)
                                Debug.Log($"{all}{self.creature}'s extra bodypart {focusedBodyPart} was destroyed");

                            DestroyBodyPart(self, state, damageType, focusedBodyPart, attackName, attackerName, weapon);
                            extraDamage = health * -1;
                            damage = 0;

                            focusedBodyPart.health = 0;
                        }
                        else
                        {
                            if (ShadowOfOptions.debug_logs.Value && damageType is not RimBurn)
                                Debug.Log($"{all}{self.creature}'s extra bodypart {focusedBodyPart} was damaged for {tempDamage}");

                            extraDamage = 0f;

                            focusedBodyPart.afflictions.Add(Scar(self, damageType, tempDamage, focusedBodyPart, attackName, attackerName));
                            focusedBodyPart.health = health;
                        }

                        bodypartHit = true;

                        break;
                    }
                }
            }
            else
            {
                break;
            }

            if (!bodypartHit)
            {
                break;
            }
        }

        state.updateCapacities = true;

        void OverkillPrevention()
        {
            if (health > 0)
            {
                return;
            }

            float overkillPercentage = (damage - focusedBodyPart.health) / focusedBodyPart.maxHealth;

            float chanceToDestroy = (overkillPercentage - damageType.overkillMin) / (damageType.overkillMax - damageType.overkillMin);

            float rand = Random.value;

            //if (ShadowOfOptions.debug_logs.Value)
            //    Debug.Log(all + "OverkillPrevention for " + bodyPart.name + " overkillPercentage: " + overkillPercentage + " chanceToDestroy: " + chanceToDestroy + " rand: " + rand);

            if (rand > chanceToDestroy)
            {
                damage = damage + health - 1;
                health = 1;
            }
        }

        bool BombDestroyBodyparts()
        {
            if (focusedBodyPart is Finger || focusedBodyPart is Hand || focusedBodyPart is Toe || focusedBodyPart is Foot || focusedBodyPart is Ear || focusedBodyPart is Jaw || focusedBodyPart is Eye)
            {
                return true;
            }

            return false;
        }
    }

    public static void SurgicallyRemove(CreatureState self, RimState state, RimBodyPart part, bool stopBleeding, string removedObject)
    {
        DestroyBodyPart(self, state, new RimSurgicalCut(), part, "", "", null);

        if (stopBleeding)
        {
            (part.afflictions[0] as RimDestroyed).isBleeding = false;
            (part.afflictions[0] as RimDestroyed).isFresh = false;
        }

        if (removedObject == "")
        {
            return;
        }

        Creature creature = self.creature.realizedCreature;

        if (removedObject == "Spear")
        {
            AbstractSpear abstractSpear = new(creature.room.world, null, creature.room.GetWorldCoordinate(creature.mainBodyChunk.pos), creature.room.game.GetNewID(), false);
            creature.room.abstractRoom.AddEntity(abstractSpear);
            abstractSpear.pos = creature.abstractCreature.pos;
            abstractSpear.RealizeInRoom();
            return;
        }

        RimProstheticAbstract prosthetic = new(creature.room.world, creature.room.GetWorldCoordinate(creature.mainBodyChunk.pos), creature.room.game.GetNewID())
        {
            prostheticType = removedObject
        };

        creature.room.abstractRoom.AddEntity(prosthetic);
        prosthetic.RealizeInRoom();
    }
    public static void SurgicallyAttach(CreatureState self, RimState state, RimLimbReplacementOperation limbReplacement)
    {
        RimBodyPart focusedBodyPart = limbReplacement.part;

        List<RimBodyPart> subParts = new()
        {
            focusedBodyPart
        };

        List<RimBodyPart> subPartsRestricted = new();

        while (true)
        {
            bool newBodyParts = false;

            foreach (RimBodyPart part in state.bodyParts)
            {
                for (int i = 0; i < subParts.Count; i++)
                {
                    if (!subParts.Contains(part) && !subPartsRestricted.Contains(part) && IsSubPartOf(part, subParts[i]))
                    {
                        if (IsDestroyed(subParts[i]))
                        {
                            subPartsRestricted.Add(part);
                            continue;
                        }

                        newBodyParts = true;
                        subParts.Add(part);
                    }
                }
            }

            if (!newBodyParts)
            {
                break;
            }
        }

        for (int j = 1; j < subParts.Count; j++)
        {
            subParts[j].afflictions.Clear();

            if (limbReplacement.replacement != null)
            {
                subParts[j].afflictions.Add(new RimDestroyed(self, subParts[j], 0, new RimSurgicalCut(), "", ""));

                subParts[j].health = 0;
                subParts[j].efficiency = 0;
            }
            else
            {
                subParts[j].health = 1;
                subParts[j].efficiency = 1;
            }
        }

        foreach (RimAffliction affliction in focusedBodyPart.afflictions)
        {
            if (affliction is RimArtificialPartBase artificialPartBase)
            {
                string removedObject = "";

                if (affliction is RimPegLeg)
                {
                    removedObject = "Spear";
                }
                else if (affliction is not RimDenture && affliction is not RimWoodenFoot && affliction is not RimWoodenHand)
                {
                    removedObject = artificialPartBase.name;
                }

                if (removedObject == "")
                {
                    continue;
                }

                Creature creature = self.creature.realizedCreature;

                if (removedObject == "Spear")
                {
                    AbstractSpear abstractSpear = new(creature.room.world, null, creature.room.GetWorldCoordinate(creature.mainBodyChunk.pos), creature.room.game.GetNewID(), false);
                    creature.room.abstractRoom.AddEntity(abstractSpear);
                    abstractSpear.pos = creature.abstractCreature.pos;
                    abstractSpear.RealizeInRoom();
                    continue;
                }

                RimProstheticAbstract prosthetic = new(creature.room.world, creature.room.GetWorldCoordinate(creature.mainBodyChunk.pos), creature.room.game.GetNewID())
                {
                    prostheticType = removedObject
                };

                creature.room.abstractRoom.AddEntity(prosthetic);
                prosthetic.RealizeInRoom();
            }

            affliction.Remove();
        }

        focusedBodyPart.afflictions.Clear();

        focusedBodyPart.health = 1;
        focusedBodyPart.efficiency = 1;

        if (limbReplacement.replacement != null)
        {
            focusedBodyPart.afflictions.Add(limbReplacement.replacement.Invoke());
            focusedBodyPart.isBionic = true;
        }

        state.updateCapacities = true;
    }

    private static void DestroyBodyPart(CreatureState self, RimState state, RimDamageType damageType, RimBodyPart focusedBodyPart, string attackName, string attackerName, RimWeaponStats weapon)
    {
        if (focusedBodyPart == null)
        {
            return;
        }
        else if (focusedBodyPart.deathEffect == "")
        {
            focusedBodyPart.afflictions.Add(Scar(self, damageType, focusedBodyPart.health, focusedBodyPart, attackName, attackerName));
            return;
        }
        else if (focusedBodyPart is UpperTorso)
        {
            focusedBodyPart.afflictions.Add(Scar(self, damageType, focusedBodyPart.health, focusedBodyPart, attackName, attackerName));
            Kill(self);
            return;
        }

        if (weapon != null)
        {
            weapon.destroyedPart = true;
        }

        List<RimBodyPart> subParts = new()
        {
            focusedBodyPart
        };

        List<RimBodyPart> subPartsRestricted = new();

        while (true)
        {
            bool newBodyParts = false;

            foreach (RimBodyPart part in state.bodyParts)
            {
                for (int i = 0; i < subParts.Count; i++)
                {
                    if (!subParts.Contains(part) && !subPartsRestricted.Contains(part) && IsSubPartOf(part, subParts[i]))
                    {
                        if (IsDestroyed(subParts[i]))
                        {
                            subPartsRestricted.Add(part);
                            continue;
                        }

                        newBodyParts = true;
                        subParts.Add(part);
                    }
                }
            }

            if (!newBodyParts)
            {
                break;
            }
        }

        for (int j = 0; j < subParts.Count; j++)
        {
            subParts[j].afflictions.Clear();

            RimDestroyed destroyed = new(self, subParts[j], j == 0 ? 1f : 0f, damageType, attackName, attackerName);

            if (subParts[j] is RimOrgan)
            {
                destroyed.isTended = true;
            }

            subParts[j].afflictions.Add(destroyed);

            subParts[j].health = 0;
            subParts[j].efficiency = 0;

            subParts[j].isBionic = false;

            if (subParts[j].deathEffect == "Death" || subParts[j].deathEffect == "Decapitation")
            {
                Kill(self);
            }
        }

        focusedBodyPart.health = 0;
        focusedBodyPart.efficiency = 0;

        if (focusedBodyPart.deathEffect == "Death" || focusedBodyPart.deathEffect == "Decapitation")
        {
            Kill(self);
        }

        if (self.creature.realizedCreature != null)
        {
            UpdateMissingChunks(state, self.creature.realizedCreature);
        }
    }

    private static RimInjury Scar(CreatureState self, RimDamageType damageType, float damage, RimBodyPart focusedBodyPart, string attackName, string attackerName)
    {
        if (damageType.headiffs.Count >= 2 && damageType.headiffs[2] == "Bruise" && !focusedBodyPart.isSolid && !focusedBodyPart.isInternal || damageType.armourCategory == "Blunt" && focusedBodyPart is RimOrgan && !focusedBodyPart.isDelicate)
        {
            return new(self, focusedBodyPart, damage, damageType, attackName, attackerName);
        } //bruises never scar

        float oddsOfScarring;

        if (focusedBodyPart is Brain)
        {
            oddsOfScarring = 100;
        }
        else if (focusedBodyPart.isDelicate)
        {
            oddsOfScarring = 50f * Mathf.Clamp((damage - 1) / 5, 0, 1);
        }
        else
        {
            oddsOfScarring = (focusedBodyPart.isSolid ? 1f : 2f) * Mathf.Clamp((damage - 4) / 10, 0, 1);
        }

        if (Random.value * 100 >= oddsOfScarring)
        {
            return new(self, focusedBodyPart, damage, damageType, attackName, attackerName);
        }

        RimScar scar = new(self, focusedBodyPart, damage, damageType, attackName, attackerName);

        float pain = Random.value;

        if (pain > 0.9f)
        {
            scar.painCategory = "painful";
        }
        else if (pain > 0.7f)
        {
            scar.painCategory = "aching";
        }
        else if (pain > 0.5f)
        {
            scar.painCategory = "itchy";
        }

        if (focusedBodyPart.isDelicate)
        {
            scar.isPermanent = true;
            scar.isRevealed = true;

            scar.isTended = true;
            scar.isBleeding = false;
        }

        if (scar.isPermanent)
        {
            scar.scarDamage = damage;
        }
        else
        {
            scar.scarDamage = Mathf.Lerp(1, damage / 2, Random.value);
        }

        return scar;
    }

    public static void UpdateMissingChunks(RimState state, Creature creature)
    {
        state.missingBodyChunks = new();

        List<bool> bodyChunks = new();

        for (int i = 0; i < creature.bodyChunks.Length; i++)
        {
            bodyChunks.Add(false);
        }

        foreach (RimBodyPart part in state.bodyParts)
        {
            if (!IsDestroyed(part) && part is not Neck)
            {
                foreach (int connectedBodyChunk in part.connectedBodyChunks)
                {
                    bodyChunks[connectedBodyChunk] = true;
                }
            }
        }

        for (int i = 0; i < bodyChunks.Count; i++)
        {
            if (!bodyChunks[i])
            {
                state.missingBodyChunks.Add(i);
            }
        }
    }

    public static void Kill(CreatureState self)
    {
        if (self.creature == null)
        {
            self.Die();
        }
        else if (self.creature.realizedCreature == null)
        {
            self.creature.Die();
        }
        else
        {
            self.creature.realizedCreature.Die();
        }
    }
    public static void DestroyBurn(CreatureState self)
    {
        if (self.creature == null)
        {
            return;
        }

        if (ShadowOfOptions.debug_logs.Value)
            Debug.Log($"{all} {self.creature} was destroyed by burning");

        if (self.creature.realizedCreature == null)
        {
            self.creature.Destroy();
        }
        else
        {
            Creature crit = self.creature.realizedCreature;

            Vector2 vector = Vector2.Lerp(crit.firstChunk.pos, crit.firstChunk.lastPos, 0.35f);
            crit.room.AddObject(new SootMark(crit.room, vector, 80f, true));

            for (int k = 0; k < 2; k++)
            {
                Smoke.Smolder smolder = new(crit.room, crit.mainBodyChunk.pos, crit.mainBodyChunk, null);

                if (smolder != null)
                {
                    crit.room.AddObject(smolder);
                }
            }

            crit.Destroy();
            self.creature.Destroy();
        }
    }

    public static void Burn(RimState state)
    {
        if (!state.onFire) //currently chance to be set on fire is guaranteed as nothing reduces flamability I didn't bother adding the flamability stat
        {
            state.fireRate = 40;
            state.onFire = true;
            state.fireSize = Random.Range(0.15f, 0.25f);

            state.onFireMentalBreak = Random.Range(100, 250); //I couldn't find a exact number of ticks the onFire Mental Break lasts in RimWorld so this is just a guess, it is also just a temporary number
        }
    }

    public static int BloodLossMultiplier(RimBodyPart part)
    {
        return part is Heart ? 5 : part is Neck ? 3 : 1;
    }

    #region Stats
    public static float ImmunityGainSpeed(CreatureState self, RimState state, bool hibernating = false)
    {
        float value = (state.bloodFiltration / 2) + 0.5f;

        float foodMultiplier;

        if (self.creature.realizedCreature is Player player && player.Malnourished)
        {
            foodMultiplier = state.hasEaten ? 0.9f : 0.7f;
        }
        else
        {
            foodMultiplier = state.hasEaten ? 1f : 0.9f;
        }

        value *= foodMultiplier;

        if (hibernating) 
        {
            value *= 1.05f; //resting in a animal sleeping box
            value *= 1.1f; //resting
        }

        return value;
    }

    public static float EatingSpeed(RimState state)
    {
        float value = (1 + (state.eating - 1f) * 0.95f) * (1 + (state.manipulation - 1f) * 0.3f);

        return Mathf.Max(0.15f, value);
    }

    #region Medical
    public static float MedicalOperationSpeed(RimState state)
    {
        float value = (0.4f + (0.06f * state.medicalSkill)) * (1 + (state.manipulation - 1f)) * (1 + (state.sight - 1f) * 0.7f);

        return value;
    }
    public static float MedicalSurgerySuccessChance(RimState state)
    {
        float value = state.medicalSkill switch
        {
            0 => 0.1f,
            1 => 0.2f,
            2 => 0.3f,
            3 => 0.4f,
            4 => 0.5f,
            5 => 0.6f,
            6 => 0.7f,
            7 => 0.75f,
            8 => 0.8f,
            9 => 0.85f,
            10 => 0.9f,
            11 => 0.92f,
            12 => 0.94f,
            13 => 0.96f,
            14 => 0.98f,
            15 => 1f,
            16 => 1.02f,
            17 => 1.04f,
            18 => 1.06f,
            19 => 1.08f,
            20 => 1.1f,
            _ => 0
        };

        value *= (1 + (state.manipulation - 1f)) * Mathf.Min(1, 1 + (state.sight - 1f) * 0.4f);

        return value;
    }
    public static float MedicalTendQuality(RimState state)
    {
        float value = state.medicalSkill switch
        {
            0 => 0.2f,
            1 => 0.3f,
            2 => 0.4f,
            3 => 0.5f,
            4 => 0.6f,
            5 => 0.7f,
            6 => 0.8f,
            7 => 0.9f,
            8 => 1f,
            9 => 1.05f,
            10 => 1.1f,
            11 => 1.15f,
            12 => 1.2f,
            13 => 1.25f,
            14 => 1.3f,
            15 => 1.35f,
            16 => 1.4f,
            17 => 1.45f,
            18 => 1.5f,
            19 => 1.525f,
            20 => 1.55f,
            _ => 0
        };

        value *= Mathf.Min(1.4f, state.manipulation) * Mathf.Min(1.4f, 1 + (state.sight - 1f) * 0.7f);

        return value;
    }
    public static float MedicalTendSpeed(RimState state)
    {
        float value = Mathf.Max(0.1f, (0.4f + (0.06f * state.medicalSkill)) * state.manipulation * Mathf.Min(1.3f, 1 + (state.sight - 1f) * 0.8f));

        return value;
    }

    public static void TendAffliction(RimState state, CreatureState tender, CreatureState tendee)
    {
        state.tendAffliction.tendQuality = Mathf.Clamp(MedicalTendQuality(state) * 0.3f * (tender == tendee ? 0.7f : 1) * Random.Range(0.75f, 1.25f), 0, 0.7f);
    }
    public static void TendAffliction(RimState state, RimTendableAffliction affliction)
    {
        affliction.tendQuality = Mathf.Clamp(MedicalTendQuality(state) * 0.3f * 0.7f, 0, 0.7f);
    }
    #endregion
    #endregion

    public static List<RimBodyPart> BodyPartSet(Creature self)
    {
        CreatureState creatureState = self.State;

        List<RimBodyPart> bodyParts;

        //CreatureTemplate.Type template = self.abstractCreature.creatureTemplate.type;

        bool fullBodyPartAmount = true;

        if (self is Player player)
        {
            if (!fullBodyPartAmount)
            {
                bodyParts = new(21)
                {
                    new UpperTorso(creatureState),

                    new Neck(creatureState),
                        new Head(creatureState),
                            new Skull(creatureState),
                                new Brain(creatureState),
                        new Eye(creatureState),
                        new Ear(creatureState),
                        new Nose(creatureState),
                        new Jaw(creatureState),

                    new Spine(creatureState),

                    new Stomach(creatureState),
                    new Heart(creatureState),
                    new Lung(creatureState),
                    new Kidney(creatureState),
                    new Liver(creatureState),

                    new Shoulder(creatureState),
                        new Arm(creatureState),
                            new Hand(creatureState),

                    new Leg(creatureState),
                        new SlugcatPaw(creatureState),

                    new Tail(creatureState),
                };
            }
            else if (player.SlugCatClass.value == "Spear")
            {
                bodyParts = new(31)
                {
                    new UpperTorso(creatureState),

                    new Neck(creatureState),
                        new Head(creatureState),
                            new Skull(creatureState),
                                new Brain(creatureState),
                        new Eye(creatureState),
                        new Ear(creatureState),
                        new Nose(creatureState),
                        new Jaw(creatureState),

                    new Spine(creatureState),
                    new Ribcage(creatureState),
                    new Sternum(creatureState),

                    new Stomach(creatureState),
                    new Heart(creatureState),
                    new Lung(creatureState),
                    new Kidney(creatureState),
                    new Liver(creatureState),

                    new Shoulder(creatureState),
                        new Clavicle(creatureState),
                        new Arm(creatureState),
                            new Humerus(creatureState),
                            new Radius(creatureState),
                            new Hand(creatureState),
                                new SlugcatFinger(creatureState),

                    new Pelvis(creatureState),

                    new Leg(creatureState),
                        new Femur(creatureState),
                        new Tibia(creatureState),
                        new SlugcatPaw(creatureState),
                            new SlugcatToe(creatureState),

                    new Tail(creatureState),
                };
            }
            else
            {
                bodyParts = new(32)
                {
                    new UpperTorso(creatureState),

                    new Neck(creatureState),
                        new Head(creatureState),
                            new Skull(creatureState),
                                new Brain(creatureState),
                        new Eye(creatureState),
                        new Ear(creatureState),
                        new Nose(creatureState),
                        new Jaw(creatureState),
                            new Tongue(creatureState),

                    new Spine(creatureState),
                    new Ribcage(creatureState),
                    new Sternum(creatureState),

                    new Stomach(creatureState),
                    new Heart(creatureState),
                    new Lung(creatureState),
                    new Kidney(creatureState),
                    new Liver(creatureState),

                    new Shoulder(creatureState),
                        new Clavicle(creatureState),
                        new Arm(creatureState),
                            new Humerus(creatureState),
                            new Radius(creatureState),
                            new Hand(creatureState),
                                new SlugcatFinger(creatureState),

                    new Pelvis(creatureState),

                    new Leg(creatureState),
                        new Femur(creatureState),
                        new Tibia(creatureState),
                        new SlugcatPaw(creatureState),
                            new SlugcatToe(creatureState),

                    new Tail(creatureState),
                };
            }
        }
        else
        {
            bodyParts = new(31)
            {
                new UpperTorso(creatureState),

                new Neck(creatureState),
                    new Head(creatureState),
                        new Skull(creatureState),
                            new Brain(creatureState),
                    new Eye(creatureState),
                    new Ear(creatureState),
                    new Nose(creatureState),
                    new Jaw(creatureState),
                        new Tongue(creatureState),

                new Spine(creatureState),
                new Ribcage(creatureState),
                new Sternum(creatureState),

                new Stomach(creatureState),
                new Heart(creatureState),
                new Lung(creatureState),
                new Kidney(creatureState),
                new Liver(creatureState),

                new Shoulder(creatureState),
                    new Clavicle(creatureState),
                    new Arm(creatureState),
                        new Humerus(creatureState),
                        new Radius(creatureState),
                        new Hand(creatureState),
                            new SlugcatFinger(creatureState),

                new Pelvis(creatureState),

                new Leg(creatureState),
                    new Femur(creatureState),
                    new Tibia(creatureState),
                    new SlugcatPaw(creatureState),
                        new SlugcatToe(creatureState)
            };
        }

        return bodyParts;
    }

    public static bool IsPartNecessary(RimBodyPart part)
    {
        return part.deathEffect != "Destroy" ||
            part is Spine ||
            part is RimOrgan;
    }
}