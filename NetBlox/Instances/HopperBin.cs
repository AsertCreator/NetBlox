using MoonSharp.Interpreter;
using NetBlox.Instances.Services;
using NetBlox.Runtime;
using NetBlox.Runtime.Bridges;
using NetBlox.Structs;

namespace NetBlox.Instances;

[Creatable]
[ExplorerIconIndex(22)]
public class HopperBin : BackpackItem
{
    [ScriptCallable(RequiredLevel = SimpleSecurityCapabilityLevel.LocalUser)]
    public bool Active { get; set; }
    [ScriptCallable(RequiredLevel = SimpleSecurityCapabilityLevel.LocalUser)]
    public BinType BinType { get; set; }
    [ScriptCallable(RequiredLevel = SimpleSecurityCapabilityLevel.LocalUser)]
    public LuaEvent Deselected { get; } = new LuaEvent();
    [ScriptCallable(RequiredLevel = SimpleSecurityCapabilityLevel.LocalUser)]
    public LuaEvent Selected { get; } = new LuaEvent();

    public override string ClassName => nameof(HopperBin);

    public HopperBin(ulong id, GameManager gameManager) : base(id, gameManager)
    {
    }

    public override void InvokeSelected()
    {
        UserInputService userInputService = Root.GetService<UserInputService>();
        Mouse? mouse = userInputService.TryGetMouse();

        if (mouse != null)
            Selected.Fire([DynValue.NewUserData(InstanceBridge.PushUserData(GameManager, mouse))]);
        else
            Selected.Fire([]);
    }
    public override void InvokeDeselected()
    {
        Deselected?.Fire([]);
    }
    public override void InvokeActivated()
    {
        switch (BinType)
        {
            case BinType.Hammer:
            {
                
                break;
            }
        }
    }

    public override bool IsA(string className)
    {
        if (className != nameof(HopperBin))
            return base.IsA(className);
        return true;
    }
}