using NetBlox.Runtime;

namespace NetBlox.Instances;

[Creatable]
[ExplorerIconIndex(17)]
public class Tool : BackpackItem
{
    public override string ClassName => nameof(Tool);

    public Tool(ulong id, GameManager gameManager) : base(id, gameManager)
    {
    }

    public override bool IsA(string className)
    {
        if (className != nameof(Tool))
            return base.IsA(className);
        return true;
    }
}