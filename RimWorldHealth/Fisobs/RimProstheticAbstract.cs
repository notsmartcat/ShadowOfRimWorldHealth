using Fisobs.Core;

namespace ShadowOfRimWorldHealth;

internal sealed class RimProstheticAbstract(World world, WorldCoordinate pos, EntityID ID) : AbstractPhysicalObject(world, RimProstheticFisob.RimProsthetic, null, pos, ID)
{
    public override void Realize()
    {
        base.Realize();
        realizedObject ??= new RimProsthetic(this, Room.realizedRoom.MiddleOfTile(pos.Tile), UnityEngine.Vector2.zero);
    }

    public string prostheticType = "AllProsthetic";

    public override string ToString()
    {
        return this.SaveToString($"{prostheticType}");
    }
}