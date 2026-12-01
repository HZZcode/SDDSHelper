using System.Collections;
using Celeste;
using Microsoft.Xna.Framework;
using Monocle;

namespace SDDSHelper;

// ReSharper disable once InconsistentNaming
public class SDDSGoldenBerry(EntityData data, Vector2 offset, EntityID gid)
    : Strawberry(CloneAsGolden(data), offset, gid)
{
    public const string EntityName = "SDDSHelper/SDDSGoldenBerry";

    private bool _flyingAway;

    private static EntityData CloneAsGolden(EntityData src) => new()
    {
        ID = src.ID,
        Name = "goldenBerry",
        Level = src.Level,
        Position = src.Position,
        Origin = src.Origin,
        Width = src.Width,
        Height = src.Height,
        Nodes = src.Nodes,
        Values = src.Values
    };

    public override void Update()
    {
        base.Update();
        if (_flyingAway) return;
        var session = SceneAs<Level>().Session;
        if (session.Strawberries.Contains(ID) || Follower.Leader != null ||
            session.GetCounter(SDDSPushBlockTracker.TotalKey) <=
            session.GetCounter(SDDSPushBlockTracker.PinKey)) return;
        _flyingAway = true;
        Audio.Play("event:/game/general/strawberry_laugh", Position);
        Add(new Coroutine(FlyAwayRoutine()));
    }

    private IEnumerator FlyAwayRoutine()
    {
        Audio.Play("event:/game/general/strawberry_flyaway", Position);
        var speed = 60f;
        while (Y > SceneAs<Level>().Bounds.Top - 24)
        {
            speed = Calc.Approach(speed, 240f, 400f * Engine.DeltaTime);
            Y -= speed * Engine.DeltaTime;
            yield return null;
        }

        RemoveSelf();
    }
}