using System.Diagnostics;
using MoonSharp.Interpreter;
using NetBlox.Runtime;

namespace NetBlox.Instances.Services;

[Service]
[NotReplicated]
public class RunService : Instance
{
    [ScriptCallable(RequiredLevel = SimpleSecurityCapabilityLevel.LocalUser)]
    public LuaEvent Heartbeat { get; } = new LuaEvent();
    [ScriptCallable(RequiredLevel = SimpleSecurityCapabilityLevel.LocalUser)]
    public LuaEvent RenderStepped { get; } = new LuaEvent();
    [ScriptCallable(RequiredLevel = SimpleSecurityCapabilityLevel.LocalUser)]
    public LuaEvent PreRender { get; } = new LuaEvent();
    [ScriptCallable(RequiredLevel = SimpleSecurityCapabilityLevel.LocalUser)]
    public LuaEvent PostSimulation { get; } = new LuaEvent();
    [ScriptCallable(RequiredLevel = SimpleSecurityCapabilityLevel.LocalUser)]
    public LuaEvent PreSimulation { get; } = new LuaEvent();
    [ScriptCallable(RequiredLevel = SimpleSecurityCapabilityLevel.LocalUser)]
    public LuaEvent Stepped { get; } = new LuaEvent();

    public Stopwatch RunningStopwatch = new();
    public Stopwatch WeirdlyIndependentRenderingDeltaTimeStopwatch = new();
    public Stopwatch WeirdlyIndependentHeartbeatDeltaTimeStopwatch = new();

    private double lastWeirdlyIndependentRenderingDeltaTimeStopwatchValue = -1;

    public override string ClassName => nameof(RunService);

    public const ulong NETWORK_CONSTANT_ID = 18;

    public RunService(ulong id, GameManager gameManager) : base(NETWORK_CONSTANT_ID, gameManager)
    {
        Name = "Run Service";

        RegisterForEventId(GameEvent.EVENT_BEFORE_PHYSICS);
        RegisterForEventId(GameEvent.EVENT_AFTER_PHYSICS);
        RegisterForEventId(GameEvent.EVENT_BEFORE_RENDER);
    }

    [ScriptCallable(RequiredLevel = SimpleSecurityCapabilityLevel.LocalUser)]
    public bool IsRunMode()
    {
        return GameManager.EditorMode.IsInRunMode;
    }
    [ScriptCallable(RequiredLevel = SimpleSecurityCapabilityLevel.LocalUser)]
    public bool IsEdit()
    {
        return GameManager.EditorMode.IsInEditMode;
    }
    [ScriptCallable(RequiredLevel = SimpleSecurityCapabilityLevel.LocalUser)]
    public bool IsStudio()
    {
        return GameManager.EditorMode.IsStudio;
    }
    [ScriptCallable(RequiredLevel = SimpleSecurityCapabilityLevel.LocalUser)]
    public bool IsClient()
    {
        return GameManager.NetworkMode == Network.NetworkMode.Client;
    }
    [ScriptCallable(RequiredLevel = SimpleSecurityCapabilityLevel.LocalUser)]
    public bool IsServer()
    {
        return GameManager.NetworkMode == Network.NetworkMode.Server;
    }
    [ScriptCallable(RequiredLevel = SimpleSecurityCapabilityLevel.LocalUser)]
    public bool IsRunning()
    {
        return GameManager.ScriptsRunning;
    }
    [ScriptCallable(RequiredLevel = SimpleSecurityCapabilityLevel.RobloxEngine)]
    public void Pause()
    {
        Stop();
    }
    [ScriptCallable(RequiredLevel = SimpleSecurityCapabilityLevel.RobloxEngine)]
    public void Stop()
    {
        RunningStopwatch.Stop();

        GameManager.PhysicsSolver?.CanRun = false;
        GameManager.ScriptsRunning = false;
    }
    [ScriptCallable(RequiredLevel = SimpleSecurityCapabilityLevel.RobloxEngine)]
    public void Run()
    {
        RunningStopwatch.Restart();
        
        GameManager.PhysicsSolver?.CanRun = true;
        GameManager.ScriptsRunning = true;
    }

    public override void OnBeforePhysics()
    {
        base.OnBeforePhysics();

        int physicsFps = 60;
        if (GameManager.GameRenderer != null)
            physicsFps = GameManager.GameRenderer.PreferredFPS;

        if (Stepped.HasConnections || Stepped.HasWaiters)
        {
            Stepped.Fire([DynValue.NewNumber(1.0 / physicsFps)]);
        }
        if (PreSimulation.HasConnections || PreSimulation.HasWaiters)
        {
            PreSimulation.Fire([DynValue.NewNumber(RunningStopwatch.ElapsedMilliseconds / 1000.0), DynValue.NewNumber(1.0 / physicsFps)]);
        }
    }
    public override void OnAfterPhysics()
    {
        base.OnAfterPhysics();

        int physicsFps = 60;
        if (GameManager.GameRenderer != null)
            physicsFps = GameManager.GameRenderer.PreferredFPS;
        
        double deltaTime = WeirdlyIndependentHeartbeatDeltaTimeStopwatch.ElapsedMilliseconds / 1000.0;
        if (!WeirdlyIndependentHeartbeatDeltaTimeStopwatch.IsRunning)
            deltaTime = 1.0 / physicsFps;
        WeirdlyIndependentHeartbeatDeltaTimeStopwatch.Restart();

        if (PostSimulation.HasConnections || PostSimulation.HasWaiters)
        {
            PostSimulation.Fire([DynValue.NewNumber(1.0 / physicsFps)]);
        }
        if (Heartbeat.HasConnections || Heartbeat.HasWaiters)
        {
            Heartbeat.Fire([DynValue.NewNumber(deltaTime)]);
        }
    }
    public override void OnBeforeRendering()
    {
        base.OnBeforeRendering();

        double deltaTime = WeirdlyIndependentRenderingDeltaTimeStopwatch.ElapsedMilliseconds / 1000.0;
        if (!WeirdlyIndependentRenderingDeltaTimeStopwatch.IsRunning)
            deltaTime = 1.0 / GameManager.GameRenderer!.PreferredFPS;
        WeirdlyIndependentRenderingDeltaTimeStopwatch.Restart();

        lastWeirdlyIndependentRenderingDeltaTimeStopwatchValue = deltaTime;

        if (PreRender.HasConnections || PreRender.HasWaiters)
        {
            PreRender.Fire([DynValue.NewNumber(deltaTime)]);
        }
        if (RenderStepped.HasConnections || RenderStepped.HasWaiters)
        {
            RenderStepped.Fire([DynValue.NewNumber(deltaTime)]);
        }
    }

    public override void Destroy()
    {
        if (!GameManager.GameScheduler.GetCurrentSecurityIdentity()!.RequireSimpleCapability(SimpleSecurityCapabilityLevel.DestroyServices))
            return;
        base.Destroy();
    }

    public override bool IsA(string className)
    {
        if (className != nameof(RunService))
            return base.IsA(className);
        return true;
    }
}