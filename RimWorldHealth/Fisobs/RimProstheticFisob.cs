using Fisobs.Core;
using Fisobs.Items;
using Fisobs.Properties;
using Fisobs.Sandbox;

namespace ShadowOfRimWorldHealth;

sealed class RimProstheticFisob : Fisob
{
    public static readonly AbstractPhysicalObject.AbstractObjectType RimProsthetic = new("RimProsthetic", true);
    public static readonly MultiplayerUnlocks.SandboxUnlockID RimBaseProsthetic = new("RimBaseProsthetic", true);

    public RimProstheticFisob() : base(RimProsthetic)
    {
        Icon = new RimProstheticIcon();

        SandboxPerformanceCost = new(linear: 0.35f, exponential: 0f);

        RegisterUnlock(new() { MultiplayerUnlocks.SandboxUnlockID.ScavengerBomb }, RimBaseProsthetic, parent: MultiplayerUnlocks.SandboxUnlockID.BigCentipede, data: 0);
    }

    public override AbstractPhysicalObject Parse(World world, EntitySaveData saveData, SandboxUnlock unlock)
    {
        string[] array = saveData.CustomData.Split(';');

        if (array.Length < 1)
        {
            array = new string[1];
        }

        var result = new RimProstheticAbstract(world, saveData.Pos, saveData.ID)
        {
            prostheticType = string.IsNullOrEmpty(array[0]) ? "AllProsthetic" : array[0]
        };

        return result;
    }

    static readonly RimMedicineProperties properties = new();

    public override ItemProperties Properties(PhysicalObject forObject)
    {
        return properties;
    }
}

sealed class RimProstheticIcon : Icon
{
    public override int Data(AbstractPhysicalObject apo)
    {
        return apo is RimProstheticAbstract ? 1 : 0;
    }

    public override UnityEngine.Color SpriteColor(int data)
    {
        return UnityEngine.Color.red;
    }

    public override string SpriteName(int data)
    {
        return "Kill_Leech";
    }
}