using System.Numerics;
using System.Runtime.CompilerServices;

namespace NetBlox;

public static class MathExtensions
{
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    public static bool WithinError(this float a, float b, float error)
    {
        if (MathF.Abs(a - b) <= error * 2)
            return true;
        return false;
    }
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    public static bool WithinError(this Vector3 a, Vector3 b, float error)
    {
        return a.X.WithinError(b.X, error) && a.Y.WithinError(b.Y, error) && a.Z.WithinError(b.Z, error);
    }
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    public static bool WithinError(this Quaternion a, Quaternion b, float error)
    {
        return a.X.WithinError(b.X, error) && a.Y.WithinError(b.Y, error) && a.Z.WithinError(b.Z, error) && a.W.WithinError(b.W, error);
    }
    public static Vector3 Snap(this Vector3 v3, float snap)
    {
        return new Vector3(
            (int)(v3.X / snap) * snap,
            (int)(v3.Y / snap) * snap,
            (int)(v3.Z / snap) * snap
        );
    }
}