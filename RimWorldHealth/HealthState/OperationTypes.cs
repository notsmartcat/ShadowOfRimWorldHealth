using System;

namespace ShadowOfRimWorldHealth;

public class RimOperation(string name, string subName, RimBodyPart part, int[] medicalRequirments, Type requiredObject = null, string requiredObjectName = "")
{
    public string name = name;
    public string subName = subName;

    public RimBodyPart part = part;

    public bool isSuspended = false;

    public int medicalRequired = medicalRequirments[0]; //The Medical level required to be able to operate.
    public int medicineAmount = medicalRequirments[1]; //Amount of medicine that is required to operate.
    public int medicineQuality = medicalRequirments[2]; //The minimum quality of medicine required to operate. -1 means no medicine, 0 is herbal, 1 means industrial or worse and 2 means any medicine

    public Type requiredObject = requiredObject; //The object required to operate, the object can either be on the floor near where the operation happens or can be held by the surgeon.

    public string requiredObjectName = requiredObjectName; //If the required object is a RimProsthetic then this decides what the type of the prosthetic it needs to be
}

public class RimLimbReplacementOperation(string name, string subName, RimBodyPart part, int[] medicalRequirments, Type requiredObject = null, string requiredObjectName = "", Func<RimArtificialPartBase> replacement = null) : RimOperation(name, subName, part, medicalRequirments, requiredObject, requiredObjectName)
{
    public Func<RimArtificialPartBase> replacement = replacement; //function that holds the artificial part affliction that will be applied to the body part. If empty, no affliction will be added but the part will still be fully healed.
}

public class RimRemoveOperation(string name, string subName, RimBodyPart part, int[] medicalRequirments, Type requiredObject = null, string requiredObjectName = "", string removedObject = null) : RimOperation(name, subName, part, medicalRequirments, requiredObject, requiredObjectName)
{
    public string removedObject = removedObject; //Name for the RimProsthetic object this will create. Can also be "Spear" for the Spear to be created.
}