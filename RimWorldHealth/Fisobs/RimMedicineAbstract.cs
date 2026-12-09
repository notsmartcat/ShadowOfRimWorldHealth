using Fisobs.Core;

namespace ShadowOfRimWorldHealth;

internal sealed class RimMedicineAbstract(World world, WorldCoordinate pos, EntityID ID) : AbstractPhysicalObject(world, RimMedicineFisob.RimMedicine, null, pos, ID)
{
    public override void Realize()
    {
        base.Realize();
        realizedObject ??= new RimMedicine(this, Room.realizedRoom.MiddleOfTile(pos.Tile), UnityEngine.Vector2.zero);
    }

    public int quality = 0;

    public override string ToString()
    {
        return this.SaveToString($"{quality}");
    }
}