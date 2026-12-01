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
}
