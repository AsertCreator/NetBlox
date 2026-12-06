using System.Numerics;
using NetBlox.Instances.Services;
using NetBlox.Runtime;
using NetBlox.Structs;
using Raylib_cs;

namespace NetBlox.Instances.Parts;

[Creatable]
[ExplorerIconIndex(2)]
public class Model : PVInstance
{
    public BasePart? PrimaryPart
    {
        get => GameManager.GameRegistry.GetLocalInstanceById(primaryPart) as BasePart;
        set => primaryPart = value != null ? value.InstanceID : 0;
    }

    private InstanceID primaryPart;
    private BasePart[]? partDescendants;

    public object DefferedPivotTo_NonReplicating_Lock = new();
    public CoordinateFrame? DefferedPivotTo_NonReplicating = null;

    public override string ClassName => nameof(Model);

    public Model(ulong id, GameManager gameManager) : base(id, gameManager)
    {
        RegisterForEventId(GameEvent.EVENT_BEFORE_PHYSICS);

        DescendantAdded.OnBeforeFired += (_, _) =>
        {
            partDescendants = null;
        };
        DescendantRemoved.OnBeforeFired += (_, _) =>
        {
            partDescendants = null;
        };
    }

    public BasePart[] GetPartDescendants()
    {
        if (partDescendants != null)
            return partDescendants;
        Instance[] instances = GetDescendants();
        List<BasePart> baseParts = new List<BasePart>();
        for (int i = 0; i < instances.Length; i++)
        {
            if (instances[i] is BasePart basePart)
                baseParts.Add(basePart);
        }
        partDescendants = baseParts.ToArray();
        return partDescendants;
    }

    [ScriptCallable(RequiredLevel = SimpleSecurityCapabilityLevel.LocalUser)]
    public void TranslateBy(Vector3 delta)
    {
        // how much in o() is this

        BasePart[] instances = GetPartDescendants();
        for (int i = 0; i < instances.Length; i++)
            instances[i].Position += delta;
    }

    public BasePart? TruePrimary()
    {
        BasePart? primary = PrimaryPart;
        BasePart[] instances = GetPartDescendants();

        if (primary == null)
            primary = FindFirstChild_Fast("HumanoidRootPart") as BasePart;
        if (primary == null)
            primary = FindFirstChild_Fast("Torso") as BasePart;
        if (primary == null)
            primary = instances[0];
        if (primary == null)
            return null;
        
        return primary;
    }

    /// <summary>
    /// Moves and rotates the Model to your specified CFrame. This method causes the network replication for
    /// CoordinateFrame property. If you replicate the resulting position and orientation in other ways, then
    /// use PivotTo_NonReplicating
    /// </summary>
    /// <param name="coordinateFrame"></param>
    [ScriptCallable(RequiredLevel = SimpleSecurityCapabilityLevel.LocalUser)]
    public void PivotTo(CoordinateFrame coordinateFrame)
    {
        // o(n^tree(3))

        BasePart? primary = TruePrimary();
        BasePart[] instances = GetPartDescendants();

        if (primary == null)
            return;

        Quaternion cfOrientation = Raymath.QuaternionFromMatrix(coordinateFrame.Orientation);
        Quaternion orientationDifference = cfOrientation * Quaternion.Inverse(primary.QuaternionRotation);
        Vector3 ogPrimaryPosition = primary.statePosition;

        for (int i = 0; i < instances.Length; i++)
        {
            Vector3 localPositionDifference = instances[i].statePosition - ogPrimaryPosition;
            localPositionDifference = Vector3.Transform(localPositionDifference, orientationDifference);

            CoordinateFrame localCoordinateFrame = default;
            localCoordinateFrame.Position = coordinateFrame.Position + localPositionDifference;
            localCoordinateFrame.Orientation = Raymath.QuaternionToMatrix(orientationDifference * instances[i].QuaternionRotation);

            instances[i].CFrame = localCoordinateFrame;
        }
    }
    /// <summary>
    /// This variant of PivotTo doesn't change physical representation of the BaseParts
    /// </summary>
    /// <param name="coordinateFrame"></param>
    public void QuietPivotTo(CoordinateFrame coordinateFrame)
    {
        BasePart? primary = TruePrimary();
        BasePart[] instances = GetPartDescendants();

        if (primary == null)
            return;

        Quaternion cfOrientation = Raymath.QuaternionFromMatrix(coordinateFrame.Orientation);
        Quaternion orientationDifference = cfOrientation * Quaternion.Inverse(primary.QuaternionRotation);
        Vector3 ogPrimaryPosition = primary.statePosition;

        for (int i = 0; i < instances.Length; i++)
        {
            Vector3 localPositionDifference = instances[i].statePosition - ogPrimaryPosition;
            localPositionDifference = Vector3.Transform(localPositionDifference, orientationDifference);
            instances[i].statePosition = coordinateFrame.Position + localPositionDifference;
            instances[i].stateRotation = orientationDifference * instances[i].stateRotation;
        }
    }

    /// <summary>
    /// This variant of PivotTo doesn't replicate the CFrame property by usual means. You have to replicate
    /// it by yourself somehow.
    /// </summary>
    /// <param name="coordinateFrame"></param>
    public void PivotTo_NonReplicating(CoordinateFrame coordinateFrame)
    {
        BasePart? primary = TruePrimary();
        BasePart[] instances = GetPartDescendants();

        if (primary == null)
            return;

        Quaternion cfOrientation = Raymath.QuaternionFromMatrix(coordinateFrame.Orientation);
        Quaternion orientationDifference = cfOrientation * Quaternion.Inverse(primary.QuaternionRotation);
        Vector3 ogPrimaryPosition = primary.statePosition;

        for (int i = 0; i < instances.Length; i++)
        {
            Vector3 localPositionDifference = instances[i].statePosition - ogPrimaryPosition;
            localPositionDifference = Vector3.Transform(localPositionDifference, orientationDifference);

            CoordinateFrame localCoordinateFrame = default;
            localCoordinateFrame.Position = coordinateFrame.Position + localPositionDifference;
            localCoordinateFrame.Orientation = Raymath.QuaternionToMatrix(orientationDifference * instances[i].QuaternionRotation);

            instances[i].TemporarilySuppressPropertyChangeNetworkReplication = true;
            instances[i].CFrame = localCoordinateFrame;
            instances[i].TemporarilySuppressPropertyChangeNetworkReplication = false;
        }
    }

    [ScriptCallable(RequiredLevel = SimpleSecurityCapabilityLevel.LocalUser)]
    public void BreakJoints()
    {
        Instance[] instances = GetDescendants();

        for (int i = 0; i < instances.Length; i++)
        {
            if (instances[i] is Weld weld)
                weld.Destroy();
            else if (instances[i] is Glue glue)
                glue.Destroy();
            else if (instances[i] is Snap snap)
                snap.Destroy();
            else if (instances[i] is BasePart basePart)
                basePart.Anchored = false;
        }
    }

    // ...
    public Vector3 TransformDisplacementForCollisionalSliding_Humanoid(Vector3 displacement)
    {
        BasePart? primary = TruePrimary();
        BasePart[] instances = GetPartDescendants();
        Workspace workspace = Root.GetService<Workspace>();

        if (primary == null)
            return displacement;

        const int iterations = 5;

        for (int i = 0; i < iterations; i++)
        {
            Vector3 velocity = new Vector3(displacement.X, 0, displacement.Z);
            velocity = Vector3.Normalize(velocity) * 1;

            TraceResult traceResult = workspace.Trace(primary.Position, primary.Position + velocity, delegate (BasePart? x, ref TraceResult result)
            {
                if (x != null && (x.IsDescendantOf(this) || !x.CanCollide))
                    return false;
                return true;
            });
            
            Vector3 normal = traceResult.Normal;

            if (traceResult.Fraction < 1f) // for some reason this means that the stuff collided
                displacement = displacement - Vector3.Dot(displacement, normal) * normal;
        }        

        return displacement;
    }

    public override void OnBeforePhysics()
    {
        base.OnBeforePhysics();

        if (PrimaryPart != null && !PrimaryPart.IsDescendantOf(this))
            PrimaryPart = null;

        lock (DefferedPivotTo_NonReplicating_Lock)
        {
            if (PrimaryPart != null && DefferedPivotTo_NonReplicating.HasValue)
            {
                PivotTo_NonReplicating(DefferedPivotTo_NonReplicating.Value);
                DefferedPivotTo_NonReplicating = null;
            }
        }
    }

    public override bool IsA(string className)
    {
        if (className != nameof(Model))
            return base.IsA(className);
        return true;
    }
}