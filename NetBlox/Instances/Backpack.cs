using NetBlox.Runtime;

namespace NetBlox.Instances;

[ExplorerIconIndex(20)]
public class Backpack : Instance
{
    public override string ClassName => nameof(Backpack);

    public Backpack(ulong id, GameManager gameManager) : base(id, gameManager)
    {
    }

    public override bool IsA(string className)
    {
        if (className != nameof(Backpack))
            return base.IsA(className);
        return true;
    }
}