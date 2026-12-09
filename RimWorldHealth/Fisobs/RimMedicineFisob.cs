using Fisobs.Core;
using Fisobs.Items;
using Fisobs.Properties;
using Fisobs.Sandbox;

namespace ShadowOfRimWorldHealth;

sealed class RimMedicineFisob : Fisob
{
    public static readonly AbstractPhysicalObject.AbstractObjectType RimMedicine = new("RimMedicine", true);
    public static readonly MultiplayerUnlocks.SandboxUnlockID RimHerbalMedicine = new("RimHerbalMedicine", true);
    public static readonly MultiplayerUnlocks.SandboxUnlockID RimIndustrialMedicine = new("RimIndustrialMedicine", true);
    public static readonly MultiplayerUnlocks.SandboxUnlockID RimGlitterworldMedicine = new("RimGlitterworldMedicine", true);

    public RimMedicineFisob() : base(RimMedicine)
    {
        Icon = new RimHerbalMedicineIcon();

        SandboxPerformanceCost = new(linear: 0.35f, exponential: 0f);

        RegisterUnlock(new() { MultiplayerUnlocks.SandboxUnlockID.ScavengerBomb }, RimHerbalMedicine, parent: MultiplayerUnlocks.SandboxUnlockID.BigCentipede, data: 0);
        RegisterUnlock(new() { RimHerbalMedicine }, RimIndustrialMedicine, parent: MultiplayerUnlocks.SandboxUnlockID.BigCentipede, data: 1);
        RegisterUnlock(new() { RimIndustrialMedicine }, RimGlitterworldMedicine, parent: MultiplayerUnlocks.SandboxUnlockID.BigCentipede, 2);
    }

    public override AbstractPhysicalObject Parse(World world, EntitySaveData saveData, SandboxUnlock unlock)
    {
        string[] array = saveData.CustomData.Split(';');

        if (array.Length < 1)
        {
            array = new string[1];
        }

        var result = new RimMedicineAbstract(world, saveData.Pos, saveData.ID)
        {
            quality = int.TryParse(array[0], out int q) ? q : 0,
        };

        if (unlock is SandboxUnlock u)
        {
            result.quality = u.Data;
        }

        return result;
    }

    static readonly RimMedicineProperties properties = new();

    public override ItemProperties Properties(PhysicalObject forObject)
    {
        return properties;
    }
}

sealed class RimHerbalMedicineIcon : Icon
{
    public override int Data(AbstractPhysicalObject apo)
    {
        return apo is RimMedicineAbstract ? 1 : 0;
    }

    public override UnityEngine.Color SpriteColor(int data)
    {
        return data switch
        {
            0 => UnityEngine.Color.green,
            1 => UnityEngine.Color.blue,
            _ => UnityEngine.Color.cyan,
        };
    }

    public override string SpriteName(int data)
    {
        return "Kill_Leech";
    }
}