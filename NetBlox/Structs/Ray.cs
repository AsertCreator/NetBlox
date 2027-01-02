using System.Numerics;

namespace NetBlox.Structs;

public record struct Ray
{
    public Vector3 Position;
    public Vector3 Direction;

    public Ray Unit => new Ray(Position, Vector3.Normalize(Direction));

    public Ray(Vector3 pos, Vector3 dir)
    {
        Position = pos;
        Direction = dir;
    }

    public Vector3 ClosestPoint(Vector3 point)
    {
        float denom = Direction.LengthSquared();
        float t = Vector3.Dot(point - Position, Direction) / denom;

        return Position + t * Direction;
    }
    public float Distance(Vector3 point)
    {
        return Vector3.Distance(point, ClosestPoint(point));
    }
}