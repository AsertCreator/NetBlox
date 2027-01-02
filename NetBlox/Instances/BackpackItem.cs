using NetBlox.Runtime;

namespace NetBlox.Instances;

public class BackpackItem : Instance
{
    [ScriptCallable(RequiredLevel = SimpleSecurityCapabilityLevel.LocalUser)]
    public string TextureId { get; set; } = "";

    public override string ClassName => nameof(BackpackItem);

    public BackpackItem(ulong id, GameManager gameManager) : base(id, gameManager)
    {
    }

    public virtual void InvokeSelected()
    {   
    }
    public virtual void InvokeDeselected()
    {   
    }
    public virtual void InvokeActivated()
    {
    }

    public override bool IsA(string className)
    {
        if (className != nameof(BackpackItem))
            return base.IsA(className);
        return true;
    }
}