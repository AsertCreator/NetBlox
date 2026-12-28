using System.Diagnostics;
using System.Numerics;
using System.Runtime.CompilerServices;
using Jitter2.Collision.Shapes;
using Jitter2.LinearMath;
using NetBlox.Physics;
using NetBlox.Runtime;
using NetBlox.Structs;
using PropertyChanged;
using Raylib_cs;

namespace NetBlox.Instances.Parts;

public class BasePart : PVInstance
{
    public override string ClassName => nameof(BasePart);

    [LuaAlias(Name = "anchored")]
    [ScriptCallable(RequiredLevel = SimpleSecurityCapabilityLevel.LocalUser)]
    public virtual bool Anchored 
    { 
        get => stateAnchored;
        set
        {
            stateAnchored = value;
            if (InitializationStage >= InitializationStage.Initializing)
                GameManager.PhysicsSolver?.FinalizeSetAnchoredForBasePart(this, value);
        }
    }
    [ScriptCallable(RequiredLevel = SimpleSecurityCapabilityLevel.LocalUser)]
    public virtual bool CastShadow { get; set; } = true;
    [ScriptCallable(RequiredLevel = SimpleSecurityCapabilityLevel.LocalUser)]
    public virtual bool CanCollide { get; set; } = true;
    [ScriptCallable(RequiredLevel = SimpleSecurityCapabilityLevel.LocalUser)]
    public virtual bool CanTouch { get; set; } = true;
    [ScriptCallable(RequiredLevel = SimpleSecurityCapabilityLevel.LocalUser)]
    public virtual bool Locked { get; set; }
    [ScriptCallable(RequiredLevel = SimpleSecurityCapabilityLevel.LocalUser)]
    public virtual float Transparency { get; set; }
    [ScriptCallable(RequiredLevel = SimpleSecurityCapabilityLevel.LocalUser)]
    public virtual Vector3 Velocity 
    {
        get => stateLinearVelocity;
        set
        {
            stateLinearVelocity = value;
            if (InitializationStage >= InitializationStage.Initializing)
                GameManager.PhysicsSolver?.FinalizeSetLinearVelocityForBasePart(this, value);
        }
    }
    [ScriptCallable(RequiredLevel = SimpleSecurityCapabilityLevel.LocalUser)]
    public virtual Vector3 Position 
    {
        get => statePosition;
        set
        {
            statePosition = value;
            if (InitializationStage >= InitializationStage.Initializing)
                GameManager.PhysicsSolver?.FinalizeSetPositionForBasePart(this, value);
        }
    }
    [ScriptCallable(RequiredLevel = SimpleSecurityCapabilityLevel.LocalUser)]
    public virtual Vector3 AngularVelocity 
    {
        get => stateAngularVelocity;
        set
        {
            stateAngularVelocity = value;
            if (InitializationStage >= InitializationStage.Initializing)
                GameManager.PhysicsSolver?.FinalizeSetAngularVelocityForBasePart(this, value);
        }
    }[LuaAlias(Name = "size")]
    [ScriptCallable(RequiredLevel = SimpleSecurityCapabilityLevel.LocalUser)]
    public virtual Vector3 Size
    {
        get => stateSize;
        set
        {
            stateSize = value;
            if (InitializationStage >= InitializationStage.Initializing)
                GameManager.PhysicsSolver?.FinalizeSetSizeForBasePart(this, value);
        }
    }
    [ScriptCallable(RequiredLevel = SimpleSecurityCapabilityLevel.LocalUser)]
    public virtual Vector3 Rotation
    {
        get
        {
            Vector3 euler = Raymath.QuaternionToEuler(QuaternionRotation);
            euler *= 180 / MathF.PI;
            return new Vector3(euler.Z, euler.Y, euler.X);
        }
        set
        {
            value /= 180 / MathF.PI;
            Quaternion quaternion = Raymath.QuaternionFromEuler(value.Z, value.Y, value.X);
            QuaternionRotation = quaternion;
        }
    }
    [ScriptCallable(RequiredLevel = SimpleSecurityCapabilityLevel.LocalUser)]
    public virtual BrickColor BrickColor 
    { 
        get => brickColor;
        set
        {
            brickColor = value;
            color = brickColor.Color3;
        }
    }
    [LuaAlias(Name = "Color3uint8")]
    [ScriptCallable(RequiredLevel = SimpleSecurityCapabilityLevel.LocalUser)]
    public virtual Color3 Color3
    { 
        get => color;
        set
        {
            brickColor = BrickColor.GetBrickColorByClosestColor3(value);
            color = value;
        }
    }
    public virtual Quaternion QuaternionRotation
    {
        get => stateRotation;
        set
        {
            stateRotation = value;
            if (InitializationStage >= InitializationStage.Initializing)
                GameManager.PhysicsSolver?.FinalizeSetRotationForBasePart(this, value);
        }
    }
    [NotReplicated]
    [ScriptCallable(RequiredLevel = SimpleSecurityCapabilityLevel.LocalUser)]
    [DoNotNotify]
    public virtual CoordinateFrame CFrame
    {
        get
        {
            CoordinateFrame cframe = default;
            cframe.Position = Position;
            cframe.Orientation = Raymath.QuaternionToMatrix(QuaternionRotation);
            return cframe;
        }
        set
        {
            Position = value.Position;
            QuaternionRotation = Raymath.QuaternionFromMatrix(value.Orientation);
        }
    }

    [ScriptCallable(RequiredLevel = SimpleSecurityCapabilityLevel.LocalUser)]
    public virtual LuaEvent Touched { get; } = new LuaEvent();

    public PhysicsActor? OwnPhysicsActor;
    public PhysicsAssembly? PhysicsAssembly;
    public HashSet<ulong> joints = [];

    public HashSet<BasePart> MakeJoints_Jointed = [];

    public bool stateAnchored;
    public Vector3 stateSize;
    public Vector3 statePosition;
    public Vector3 stateLinearVelocity;
    public Quaternion stateRotation = Quaternion.Identity;
    public Vector3 stateAngularVelocity;

    public Vector3 DefferedPosition;
    public Quaternion DefferedRotation;
    public Vector3 DefferedVelocity;
    public Vector3 DefferedAngularVelocity;
    public bool DefferedUpdateState;

    public object DefferedUpdateStateLock = new();

    protected BrickColor brickColor;
    protected Color3 color;

    public BasePart(ulong id, GameManager gameManager) : base(id, gameManager)
    {
        GameManager.TryGetEventForId(GameEvent.EVENT_RENDER3D)?.RegisterInstance(this); 

        Size = new Vector3(1, 1, 1);
        BrickColor = BrickColor.MediumStoneGrey; // medium something gray
    }

    public override void CommitStageDestroying()
    {
        base.CommitStageDestroying();
        GameManager.PhysicsSolver?.FinalizeDestroyForBasePart(this);
    }
    public override void CommitStageInitialize()
    {
        base.CommitStageInitialize();
        if (PhysicsAssembly == null)
            GameManager.PhysicsSolver?.AddBasePart(this);
    }

    public bool UpdateState()
    {
        bool muchChanges = false;

        if (OwnPhysicsActor == null && PhysicsAssembly == null)
            return false;

        if (InitializationStage >= InitializationStage.Initializing)
        {
            float physicsError = 0.001f;

            if (OwnPhysicsActor != null && OwnPhysicsActor.RigidBody != null)
            {
                if (!statePosition.WithinError(OwnPhysicsActor.RigidBody.Position, physicsError))
                    muchChanges = true;
                if (!stateRotation.WithinError(OwnPhysicsActor.RigidBody.Orientation, physicsError))
                    muchChanges = true;
                if (!stateLinearVelocity.WithinError(OwnPhysicsActor.RigidBody.Velocity, physicsError))
                    muchChanges = true;
                if (!stateAngularVelocity.WithinError(OwnPhysicsActor.RigidBody.AngularVelocity, physicsError))
                    muchChanges = true;

                statePosition = OwnPhysicsActor.RigidBody.Position;
                stateRotation = OwnPhysicsActor.RigidBody.Orientation;
                stateLinearVelocity = OwnPhysicsActor.RigidBody.Velocity;
                stateAngularVelocity = OwnPhysicsActor.RigidBody.AngularVelocity;
            }
            if (PhysicsAssembly != null)
            {
                if (!PhysicsAssembly.ShapeMapping.TryGetValue(this, out TransformedShape? shape))
                    return muchChanges;

                Vector3 newposition = shape.WorldBoundingBox.Center;
                Vector3 newlinearvelocity = PhysicsAssembly.CombinedRigidBody.Velocity;
                Vector3 newangularvelocity = PhysicsAssembly.CombinedRigidBody.AngularVelocity;
                Quaternion newrotation = PhysicsAssembly.CombinedRigidBody.Orientation * JQuaternion.CreateFromMatrix(shape.Transformation);

                if (!statePosition.WithinError(newposition, physicsError))
                    muchChanges = true;
                if (!stateRotation.WithinError(newrotation, physicsError))
                    muchChanges = true;
                if (!stateLinearVelocity.WithinError(newlinearvelocity, physicsError))
                    muchChanges = true;
                if (!stateAngularVelocity.WithinError(newangularvelocity, physicsError))
                    muchChanges = true;

                statePosition = newposition;
                stateRotation = newrotation;
                stateLinearVelocity = newlinearvelocity;
                stateAngularVelocity = newangularvelocity;
            }
        }

        if (muchChanges)
        {
            GameManager.PhysicsSolver?.SpatialGrid.UpdatePart(this);
        }

        return muchChanges;
    }

    public void JoinAssembliesWith(BasePart other)
    {
        if (PhysicsAssembly == null && other.PhysicsAssembly != null)
            other.JoinAssembliesWith(this);
        else if (PhysicsAssembly == null && other.PhysicsAssembly == null)
        {
            PhysicsAssembly = new PhysicsAssembly(GameManager, this);
            OwnPhysicsActor = null;

            GameManager.PhysicsSolver!.AllPhysicsAssemblies.Add(PhysicsAssembly);
        }
        else if (PhysicsAssembly != null && other.PhysicsAssembly == null)
        {
            PhysicsAssembly.AttachNewPart(other);
        }
        else if (PhysicsAssembly != null && other.PhysicsAssembly != null)
        {
            if (PhysicsAssembly == other.PhysicsAssembly)
                return;
            PhysicsAssembly.MergeWith(other.PhysicsAssembly);
        }
    }
    public void BreakAssembliesWith(BasePart other, JointInstance disconnectedJoint)
    {
        if (PhysicsAssembly == null || PhysicsAssembly != other.PhysicsAssembly)
            return;

        PhysicsAssembly.BreakBetween(this, other, disconnectedJoint);
    }
    public virtual RigidBodyShape CreateShape()
    {
        throw new NotImplementedException();
    }

    public virtual void MakeJointsWith(BasePart[] baseParts)
    {
        if (this is Part secondPart)
        {
            for (int i = 0; i < baseParts.Length; i++)
            {
                BasePart other = baseParts[i];
                if (other == this || MakeJoints_Jointed.Contains(other) || other.MakeJoints_Jointed.Contains(this))
                    continue;

                if (other is Part firstPart)
                {
                    JointInstance? joint;

                    if (TryForConnection2(firstPart, secondPart, SurfaceType.Studs, SurfaceType.Inlet) ||
                        TryForConnection2(firstPart, secondPart, SurfaceType.Inlet, SurfaceType.Studs))
                        joint = GameManager.GameRegistry.Construct<Snap>();
                    else if (TryForConnection2(firstPart, secondPart, SurfaceType.Glue, (SurfaceType)(-1)) ||
                             TryForConnection2(secondPart, firstPart, SurfaceType.Glue, (SurfaceType)(-1)))
                        joint = GameManager.GameRegistry.Construct<Glue>();
                    else if (TryForConnection2(firstPart, secondPart, SurfaceType.Weld, (SurfaceType)(-1)) ||
                             TryForConnection2(secondPart, firstPart, SurfaceType.Weld, (SurfaceType)(-1)))
                        joint = GameManager.GameRegistry.Construct<Weld>();
                    else
                        continue;

                    joint.Part0 = firstPart;
                    joint.Part1 = secondPart;
                    joint.Parent = firstPart;

                    firstPart.MakeJoints_Jointed.Add(secondPart);
                    secondPart.MakeJoints_Jointed.Add(firstPart);
                }
            }
        }
    }

    // this time i wrote it all myself trying to desloppify the engine
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    private static bool TryForConnection2(Part a, Part b, SurfaceType st1, SurfaceType st2)
    {
        a.CalculateBoundingBox(out Vector3 aMin, out Vector3 aMax);
        b.CalculateBoundingBox(out Vector3 bMin, out Vector3 bMax);

        const float bbErrorValue = 0.25f;
        const float centerErrorValue = 0.07f;
        const float cosineErrorValue = 0.0007f;

        Vector3 error = new Vector3(bbErrorValue, bbErrorValue, bbErrorValue);

        aMin -= error;
        bMin -= error;
        aMax += error;
        bMax += error;

        BoundingBox aBox = new BoundingBox(aMin, aMax);
        BoundingBox bBox = new BoundingBox(bMin, bMax);

        if (!Raylib.CheckCollisionBoxes(aBox, bBox))
            return false;
        
        for (int i = 0; i < 6; i++)
        {
            Vector3 surfaceANormal;
            BoundingBox surfaceABox;
            SurfaceType surfaceAType;

            CalculateOneSurface(a, i, out surfaceANormal, out surfaceABox, out surfaceAType);

            if (st1 != surfaceAType)
                continue;

            surfaceABox.Min -= new Vector3(centerErrorValue, centerErrorValue, centerErrorValue);
            surfaceABox.Max += new Vector3(centerErrorValue, centerErrorValue, centerErrorValue);

            for (int j = 0; j < 6; j++)
            {
                Vector3 surfaceBNormal;
                BoundingBox surfaceBBox;
                SurfaceType surfaceBType;

                CalculateOneSurface(b, j, out surfaceBNormal, out surfaceBBox, out surfaceBType);

                surfaceBBox.Min -= new Vector3(centerErrorValue, centerErrorValue, centerErrorValue);
                surfaceBBox.Max += new Vector3(centerErrorValue, centerErrorValue, centerErrorValue);

                // i need to make more comments
                // this is checking is surfaces are parallel or almost parallel then
                // this is checking if bounding boxes of surfaces touch or not then
                // this is checking if the surfaces are correct
                // if so then we say that the connection of two surfaces exist between parts

                // this is worse than the previous implementation tbf
                // but :shrug:

                if (Vector3.Dot(-surfaceANormal, surfaceBNormal) >= 1 - cosineErrorValue &&
                    Raylib.CheckCollisionBoxes(surfaceABox, surfaceBBox) &&
                    (st2 != (SurfaceType)(-1) ? surfaceBType == st2 : true))
                {
                    return true;
                }
            }
        }

        return false;
    }

    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    private static void CalculateOneSurface(Part a, int i, out Vector3 normal, out BoundingBox bbox, out SurfaceType type)
    {
        Vector3 hollowed = a.Size / 2;
        Vector3 halfsize = a.Size / 2;

        if (i == 0) // +X, right
        {
            hollowed.X = +hollowed.X;
            hollowed.Y = 0;
            hollowed.Z = 0;

            // essentially we calculate the bounding box of a surface

            Vector3 bbox_v1 = a.Position + Vector3.Transform(new(halfsize.X, -halfsize.Y, -halfsize.Z), a.QuaternionRotation);
            Vector3 bbox_v2 = a.Position + Vector3.Transform(new(halfsize.X, -halfsize.Y, +halfsize.Z), a.QuaternionRotation);
            Vector3 bbox_v3 = a.Position + Vector3.Transform(new(halfsize.X, +halfsize.Y, -halfsize.Z), a.QuaternionRotation);
            Vector3 bbox_v4 = a.Position + Vector3.Transform(new(halfsize.X, +halfsize.Y, +halfsize.Z), a.QuaternionRotation);

            bbox = GetBoundingBox(bbox_v1, bbox_v2, bbox_v3, bbox_v4);
            normal = Vector3.Normalize(Vector3.Transform(hollowed, a.QuaternionRotation));
            type = a.RightSurface;
        }
        else if (i == 1) // -X, left
        {
            hollowed.X = -hollowed.X;
            hollowed.Y = 0;
            hollowed.Z = 0;

            Vector3 bbox_v1 = a.Position + Vector3.Transform(new(-halfsize.X, -halfsize.Y, -halfsize.Z), a.QuaternionRotation);
            Vector3 bbox_v2 = a.Position + Vector3.Transform(new(-halfsize.X, -halfsize.Y, +halfsize.Z), a.QuaternionRotation);
            Vector3 bbox_v3 = a.Position + Vector3.Transform(new(-halfsize.X, +halfsize.Y, -halfsize.Z), a.QuaternionRotation);
            Vector3 bbox_v4 = a.Position + Vector3.Transform(new(-halfsize.X, +halfsize.Y, +halfsize.Z), a.QuaternionRotation);

            bbox = GetBoundingBox(bbox_v1, bbox_v2, bbox_v3, bbox_v4);
            normal = Vector3.Normalize(Vector3.Transform(hollowed, a.QuaternionRotation));
            type = a.LeftSurface;
        }
        else if (i == 2) // +Y, top
        {
            hollowed.X = 0;
            hollowed.Y = +hollowed.Y;
            hollowed.Z = 0;

            Vector3 bbox_v1 = a.Position + Vector3.Transform(new(-halfsize.X, halfsize.Y, -halfsize.Z), a.QuaternionRotation);
            Vector3 bbox_v2 = a.Position + Vector3.Transform(new(-halfsize.X, halfsize.Y, +halfsize.Z), a.QuaternionRotation);
            Vector3 bbox_v3 = a.Position + Vector3.Transform(new(+halfsize.X, halfsize.Y, -halfsize.Z), a.QuaternionRotation);
            Vector3 bbox_v4 = a.Position + Vector3.Transform(new(+halfsize.X, halfsize.Y, +halfsize.Z), a.QuaternionRotation);
            
            bbox = GetBoundingBox(bbox_v1, bbox_v2, bbox_v3, bbox_v4);
            normal = Vector3.Normalize(Vector3.Transform(hollowed, a.QuaternionRotation));
            type = a.TopSurface;
        }
        else if (i == 3) // -Y, bottom
        {
            hollowed.X = 0;
            hollowed.Y = -hollowed.Y;
            hollowed.Z = 0;

            Vector3 bbox_v1 = a.Position + Vector3.Transform(new(-halfsize.X, -halfsize.Y, -halfsize.Z), a.QuaternionRotation);
            Vector3 bbox_v2 = a.Position + Vector3.Transform(new(-halfsize.X, -halfsize.Y, +halfsize.Z), a.QuaternionRotation);
            Vector3 bbox_v3 = a.Position + Vector3.Transform(new(+halfsize.X, -halfsize.Y, -halfsize.Z), a.QuaternionRotation);
            Vector3 bbox_v4 = a.Position + Vector3.Transform(new(+halfsize.X, -halfsize.Y, +halfsize.Z), a.QuaternionRotation);
            
            bbox = GetBoundingBox(bbox_v1, bbox_v2, bbox_v3, bbox_v4);
            normal = Vector3.Normalize(Vector3.Transform(hollowed, a.QuaternionRotation));
            type = a.BottomSurface;
        }
        else if (i == 4) // +Z, back
        {
            hollowed.X = 0;
            hollowed.Y = 0;
            hollowed.Z = +hollowed.Z;

            Vector3 bbox_v1 = a.Position + Vector3.Transform(new(-halfsize.X, -halfsize.Y, +halfsize.Z), a.QuaternionRotation);
            Vector3 bbox_v2 = a.Position + Vector3.Transform(new(-halfsize.X, +halfsize.Y, +halfsize.Z), a.QuaternionRotation);
            Vector3 bbox_v3 = a.Position + Vector3.Transform(new(+halfsize.X, -halfsize.Y, +halfsize.Z), a.QuaternionRotation);
            Vector3 bbox_v4 = a.Position + Vector3.Transform(new(+halfsize.X, +halfsize.Y, +halfsize.Z), a.QuaternionRotation);
            
            bbox = GetBoundingBox(bbox_v1, bbox_v2, bbox_v3, bbox_v4);
            normal = Vector3.Normalize(Vector3.Transform(hollowed, a.QuaternionRotation));
            type = a.BackSurface;
        }
        else if (i == 5) // -Z, front
        {
            hollowed.X = 0;
            hollowed.Y = 0;
            hollowed.Z = -hollowed.Z;

            Vector3 bbox_v1 = a.Position + Vector3.Transform(new(-halfsize.X, -halfsize.Y, -halfsize.Z), a.QuaternionRotation);
            Vector3 bbox_v2 = a.Position + Vector3.Transform(new(-halfsize.X, +halfsize.Y, -halfsize.Z), a.QuaternionRotation);
            Vector3 bbox_v3 = a.Position + Vector3.Transform(new(+halfsize.X, -halfsize.Y, -halfsize.Z), a.QuaternionRotation);
            Vector3 bbox_v4 = a.Position + Vector3.Transform(new(+halfsize.X, +halfsize.Y, -halfsize.Z), a.QuaternionRotation);
            
            bbox = GetBoundingBox(bbox_v1, bbox_v2, bbox_v3, bbox_v4);
            normal = Vector3.Normalize(Vector3.Transform(hollowed, a.QuaternionRotation));
            type = a.FrontSurface;
        }
        else
        {
            bbox = default;
            normal = default;
            type = (SurfaceType)(-2);
        }
    }
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    public static BoundingBox GetBoundingBox(Vector3 v1, Vector3 v2, Vector3 v3, Vector3 v4)
    {
        Vector3 min = Vector3.Min(Vector3.Min(v1, v2), Vector3.Min(v3, v4));
        Vector3 max = Vector3.Max(Vector3.Max(v1, v2), Vector3.Max(v3, v4));

        return new BoundingBox(min, max);
    }
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    public virtual void CalculateBoundingBox(out Vector3 min, out Vector3 max)
    {
        if (QuaternionRotation != Quaternion.Identity)
        {
            Quaternion quaternion = QuaternionRotation;
            Vector3 size = Size;

            Vector3 v3_0 = Vector3.Transform(new Vector3(size.X, size.Y, size.Z) / 2, quaternion);
            Vector3 v3_1 = Vector3.Transform(new Vector3(size.X, size.Y, -size.Z) / 2, quaternion);
            Vector3 v3_2 = Vector3.Transform(new Vector3(size.X, -size.Y, size.Z) / 2, quaternion);
            Vector3 v3_3 = Vector3.Transform(new Vector3(size.X, -size.Y, -size.Z) / 2, quaternion);
            Vector3 v3_4 = Vector3.Transform(new Vector3(-size.X, size.Y, size.Z) / 2, quaternion);
            Vector3 v3_5 = Vector3.Transform(new Vector3(-size.X, size.Y, -size.Z) / 2, quaternion);
            Vector3 v3_6 = Vector3.Transform(new Vector3(-size.X, -size.Y, size.Z) / 2, quaternion);
            Vector3 v3_7 = Vector3.Transform(new Vector3(-size.X, -size.Y, -size.Z) / 2, quaternion);

            // i'm so sorry

            Vector3 tempmin = new Vector3(
                MathF.Min(MathF.Min(MathF.Min(MathF.Min(MathF.Min(MathF.Min(MathF.Min(v3_0.X, v3_1.X), v3_2.X), v3_3.X), v3_4.X), v3_5.X), v3_6.X), v3_7.X),
                MathF.Min(MathF.Min(MathF.Min(MathF.Min(MathF.Min(MathF.Min(MathF.Min(v3_0.Y, v3_1.Y), v3_2.Y), v3_3.Y), v3_4.Y), v3_5.Y), v3_6.Y), v3_7.Y),
                MathF.Min(MathF.Min(MathF.Min(MathF.Min(MathF.Min(MathF.Min(MathF.Min(v3_0.Z, v3_1.Z), v3_2.Z), v3_3.Z), v3_4.Z), v3_5.Z), v3_6.Z), v3_7.Z)
            );
            Vector3 tempmax = new Vector3(
                MathF.Max(MathF.Max(MathF.Max(MathF.Max(MathF.Max(MathF.Max(MathF.Max(v3_0.X, v3_1.X), v3_2.X), v3_3.X), v3_4.X), v3_5.X), v3_6.X), v3_7.X),
                MathF.Max(MathF.Max(MathF.Max(MathF.Max(MathF.Max(MathF.Max(MathF.Max(v3_0.Y, v3_1.Y), v3_2.Y), v3_3.Y), v3_4.Y), v3_5.Y), v3_6.Y), v3_7.Y),
                MathF.Max(MathF.Max(MathF.Max(MathF.Max(MathF.Max(MathF.Max(MathF.Max(v3_0.Z, v3_1.Z), v3_2.Z), v3_3.Z), v3_4.Z), v3_5.Z), v3_6.Z), v3_7.Z)
            );

            min = tempmin + Position;
            max = tempmax + Position;
        }
        else
        {
            min = Position - Size / 2;
            max = Position + Size / 2;
        }
    }

    public override bool IsA(string className)
    {
        if (className != nameof(BasePart))
            return base.IsA(className);
        return true;
    }
}