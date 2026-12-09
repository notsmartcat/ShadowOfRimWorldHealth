using RWCustom;
using UnityEngine;
using static RoomCamera;

using static ShadowOfRimWorldHealth.RimWorldHealth;

namespace ShadowOfRimWorldHealth;

internal sealed class RimMedicine : PlayerCarryableItem, IDrawable
{
    #region Public
    public override float ThrowPowerFactor => 1f;

    public bool AutomaticPickUp => false;

    public RimMedicineAbstract Abstr { get; }
    #endregion

    #region Private
    private float darkness;

    private Vector2 rotation;
    private Vector2 lastRotation;

    private Color blackColor;
    #endregion

    public RimMedicine(RimMedicineAbstract abstr, Vector2 pos, Vector2 vel) : base(abstr)
    {
        Abstr = abstr;

        bodyChunks = new[] 
        { 
            new BodyChunk(this, 0, pos + vel, 4, 0.35f) 
            {
                goThroughFloors = false
            }
        };
        bodyChunks[0].lastPos = bodyChunks[0].pos;
        bodyChunks[0].vel = vel;

        bodyChunkConnections = new BodyChunkConnection[0];
        airFriction = 0.999f;
        gravity = 0.9f;
        bounce = 0.3f;
        surfaceFriction = 0.45f;
        collisionLayer = 2;
        waterFriction = 0.92f;
        buoyancy = 0.75f;

        rotation = Custom.RNV();
        lastRotation = rotation;
    }

    public override void PlaceInRoom(Room placeRoom)
    {
        base.PlaceInRoom(placeRoom);
        firstChunk.HardSetPosition(placeRoom.MiddleOfTile(abstractPhysicalObject.pos));
        rotation = Custom.RNV();
        lastRotation = rotation;
        canBeHitByWeapons = false;
    }

    public override void TerrainImpact(int chunk, IntVector2 direction, float speed, bool firstContact)
    {
        base.TerrainImpact(chunk, direction, speed, firstContact);
        if (firstContact && speed > 10f)
        {
            room.PlaySound(SoundID.Lizard_Light_Terrain_Impact, firstChunk.pos, 0.35f, 2f);
        }
    }

    public void InitiateSprites(SpriteLeaser sLeaser, RoomCamera rCam)
    {
        sLeaser.sprites = new FSprite[1];
        sLeaser.sprites[0] = new("pixel", true)
        {
            scale = 10f,
            color = Abstr.quality switch
            {
                0 => Color.green,
                1 => Color.blue,
                _ => Color.cyan,
            }
        };

        AddToContainer(sLeaser, rCam, null);
    }

    public void DrawSprites(SpriteLeaser sLeaser, RoomCamera rCam, float timeStacker, Vector2 camPos)
    {
        Vector2 vector = Vector2.Lerp(firstChunk.lastPos, firstChunk.pos, timeStacker);
        Vector2 vector2 = Vector3.Slerp(lastRotation, rotation, timeStacker);

        darkness = rCam.room.Darkness(vector) * (1f - rCam.room.LightSourceExposure(vector));

        Vector2 pos = Vector2.Lerp(firstChunk.lastPos, firstChunk.pos, timeStacker);
        float num = Mathf.InverseLerp(305f, 380f, timeStacker);
        pos.y -= 20f * Mathf.Pow(num, 3f);

        darkness = rCam.room.Darkness(pos);
        darkness *= 1f - 0.5f * rCam.room.LightSourceExposure(pos);

        sLeaser.sprites[0].x = pos.x - camPos.x;
        sLeaser.sprites[0].y = pos.y - camPos.y;

        sLeaser.sprites[0].rotation = Custom.VecToDeg(vector2);

        if (blink > 0 && Random.value < 0.5f)
        {
            sLeaser.sprites[0].color = blinkColor;
        }
        else
        {
            sLeaser.sprites[0].color = Abstr.quality switch
            {
                0 => Color.green,
                1 => Color.blue,
                _ => Color.cyan,
            };

            sLeaser.sprites[0].color = Color.Lerp(sLeaser.sprites[0].color, blackColor, darkness);
        }

        if (slatedForDeletetion || room != rCam.room)
        {
            sLeaser.CleanSpritesAndRemove();
        }
    }

    public void ApplyPalette(SpriteLeaser sLeaser, RoomCamera rCam, RoomPalette palette)
    {
        blackColor = palette.blackColor;
        //earthColor = Color.Lerp(palette.fogColor, palette.blackColor, 0.5f);
    }

    public void AddToContainer(SpriteLeaser sLeaser, RoomCamera rCam, FContainer newContainer)
    {
        newContainer ??= rCam.ReturnFContainer("Items");

        foreach (FSprite val in sLeaser.sprites)
        {
            val.RemoveFromContainer();
            newContainer.AddChild((FNode)(object)val);
        }
    }

    public override void Update(bool eu)
    {
        ChangeCollisionLayer(grabbedBy.Count == 0 ? 2 : 1);
        firstChunk.collideWithTerrain = grabbedBy.Count == 0;
        firstChunk.collideWithSlopes = grabbedBy.Count == 0;

        base.Update(eu);
        lastRotation = rotation;

        if (room.game.devToolsActive && Input.GetKey("b"))
        {
            BodyChunk firstChunk = base.firstChunk;
            firstChunk.vel += Custom.DirVec(firstChunk.pos, Futile.mousePosition) * 3f;
        }

        if (firstChunk.ContactPoint.y < 0)
        {
            rotation = (rotation - Custom.PerpendicularVector(rotation) * 0.1f * firstChunk.vel.x).normalized;
            firstChunk.vel.x *= 0.8f;
        }
    }

    public override void Grabbed(Creature.Grasp grasp)
    {
        base.Grabbed(grasp);

        if (grasp == null || grasp.grabber == null || grasp.grabber.State == null || !healthState.TryGetValue(grasp.grabber.State, out RimState state) || (grasp.grabber is not Player && grasp.grabber is not Scavenger))
        {
            return;
        }

        if (state.storedMedicine.Count < ShadowOfOptions.stored_medicine.Value)
        {
            state.storedMedicine.Add(Abstr.quality);

            Destroy();
        }
        else if (Abstr.quality > 0)
        {
            int validReplacement = -1;

            for (int i = 0; i < state.storedMedicine.Count; i++)
            {
                if (state.storedMedicine[i] < Abstr.quality)
                {
                    if (Abstr.quality == 2 && state.storedMedicine[i] == 1)
                    {
                        if (validReplacement == -1)
                            validReplacement = i;
                        continue;
                    } //Save a slot to replace the earliest stored Industrial Medicine in case there are no Herbal medicines, if a Herbal medicine is found it will always be replaced and this will be ignored.

                    ReplaceMedicine(i);
                    return;
                }
            }

            if (validReplacement != -1)
            {
                ReplaceMedicine(validReplacement);
                return;
            }
        }

        void ReplaceMedicine(int i)
        {
            (Abstr.quality, state.storedMedicine[i]) = (state.storedMedicine[i], Abstr.quality);
        }
    }
}