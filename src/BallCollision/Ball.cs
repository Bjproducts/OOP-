using System.Numerics;

namespace BallCollision;

public class Ball
{
    private Vector2 _center;
    private Vector2 _velocity;

    public Ball(Vector2 center, Vector2 velocity, int radius)
    {
        if (radius <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(radius), "Radius must be greater than zero.");
        }

        _center = center;
        _velocity = velocity;
        Radius = radius;
    }

    public Vector2 Center => _center;

    public Vector2 Velocity => _velocity;

    public int Radius { get; }

    public int Hits { get; private set; }

    public int TotalHits { get; private set; }

    public void Move(float elapsedSeconds)
    {
        _center += _velocity * elapsedSeconds;
    }

    public bool CheckCollision(Ball target)
    {
        ArgumentNullException.ThrowIfNull(target);

        if (ReferenceEquals(this, target))
        {
            return false;
        }

        Vector2 distance = target._center - _center;
        int combinedRadius = Radius + target.Radius;

        if (distance.LengthSquared() >= combinedRadius * combinedRadius)
        {
            return false;
        }

        ProcessCollision(target);
        return true;
    }

    private void ProcessCollision(Ball tar)
    {
        Vector2 dist = tar._center - _center;
        Vector2 myNorm = Vector2.Normalize(tar._center - _center);
        Vector2 targetNorm = Vector2.Normalize(_center - tar._center);

        Vector2 centerMassVelocity =
            (_velocity * ((float)Radius / (Radius + tar.Radius))) +
            (tar._velocity * ((float)tar.Radius / (Radius + tar.Radius)));

        _velocity -= centerMassVelocity;
        _velocity = Vector2.Reflect(_velocity, myNorm);
        _velocity += centerMassVelocity;
        Hits++;
        TotalHits++;

        tar._velocity -= centerMassVelocity;
        tar._velocity = Vector2.Reflect(tar._velocity, targetNorm);
        tar._velocity += centerMassVelocity;
        tar.Hits++;
        tar.TotalHits++;

        tar._center += dist *
            ((float)(Radius + tar.Radius - dist.Length()) / (Radius + tar.Radius));
    }
}
