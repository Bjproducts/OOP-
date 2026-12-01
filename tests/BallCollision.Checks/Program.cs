using System.Numerics;
using BallCollision;

Ball first = new(new Vector2(0, 0), new Vector2(2, 0), 10);
Ball second = new(new Vector2(15, 0), new Vector2(-1, 0), 10);

Require(first.CheckCollision(second), "The overlapping balls should collide.");
Require(first.Velocity == new Vector2(-1, 0), "The first ball should bounce left.");
Require(second.Velocity == new Vector2(2, 0), "The second ball should bounce right.");
Require(first.Hits == 1 && second.Hits == 1, "Both hit counters should increase.");
Require(first.TotalHits == 1 && second.TotalHits == 1, "Both total counters should increase.");

Ball farAway = new(new Vector2(100, 100), Vector2.Zero, 5);
Require(!first.CheckCollision(farAway), "Balls far apart should not collide.");

Console.WriteLine("All collision checks passed.");

static void Require(bool condition, string message)
{
    if (!condition)
    {
        throw new InvalidOperationException(message);
    }
}

