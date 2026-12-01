using Celeste;
using Monocle;

namespace SDDSHelper;

[Tracked]
// ReSharper disable once InconsistentNaming
public class SDDSPushBlockTracker : Entity
{
    public const string CanyonCounterKey = "pushBlocksHit";
    public const string TotalKey = "SDDSHelper/pushBlocksHitTotal";
    public const string PinKey = "SDDSHelper/pushBlocksHitPin";

    private int _lastSeen;

    public override void Added(Scene scene)
    {
        base.Added(scene);
        _lastSeen = (Scene as Level)?.Session.GetCounter(CanyonCounterKey) ?? 0;
    }

    public override void Update()
    {
        base.Update();
        if (Scene is not Level level) return;
        var session = level.Session;
        var current = session.GetCounter(CanyonCounterKey);
        if (current > _lastSeen) session.SetCounter(TotalKey, session.GetCounter(TotalKey) + (current - _lastSeen));
        _lastSeen = current;
    }
}