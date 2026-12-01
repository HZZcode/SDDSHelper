extern alias mm;
using Celeste;
using mm::Celeste.Mod;
using Microsoft.Xna.Framework;

namespace SDDSHelper;

// ReSharper disable once InconsistentNaming, UnusedType.Global
public class SDDSModule : EverestModule
{
    // ReSharper disable once UnusedAutoPropertyAccessor.Global
    public static SDDSModule Instance { get; private set; }

    public SDDSModule() => Instance = this;

    public override void Load()
    {
        Everest.Events.Level.OnLoadEntity += OnLoadEntity;
        Everest.Events.Level.OnLoadLevel += OnLoadLevel;
        Everest.Events.Level.OnTransitionTo += OnTransitionTo;

        StrawberryRegistry.Register(typeof(SDDSGoldenBerry), SDDSGoldenBerry.EntityName,
            tracked: false, blocksNormalCollection: true);
    }

    public override void Unload()
    {
        Everest.Events.Level.OnLoadEntity -= OnLoadEntity;
        Everest.Events.Level.OnLoadLevel -= OnLoadLevel;
        Everest.Events.Level.OnTransitionTo -= OnTransitionTo;
    }

    private static void OnLoadLevel(Level level, Player.IntroTypes intro, bool isFromLoader)
    {
        if (level.Tracker.GetEntity<SDDSPushBlockTracker>() == null) level.Add(new SDDSPushBlockTracker());
    }

    private static void OnTransitionTo(Level level, LevelData next, Vector2 direction)
    {
        var session = level.Session;
        session.SetCounter(SDDSPushBlockTracker.PinKey, session.GetCounter(SDDSPushBlockTracker.TotalKey));
    }

    private static bool OnLoadEntity(Level level, LevelData levelData, Vector2 offset, EntityData entityData)
    {
        if (entityData.Name != SDDSGoldenBerry.EntityName) return false;
        var session = level.Session;
        if (session.StartedFromBeginning && session.GetCounter(SDDSPushBlockTracker.PinKey) == 0)
            level.Add(new SDDSGoldenBerry(entityData, offset, new EntityID(levelData.Name, entityData.ID)));
        return true;
    }
}