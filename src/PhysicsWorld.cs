using Microsoft.Xna.Framework;

namespace PlatformerEngine;

/// <summary>
/// Simulates a 2D physics world with constant gravity and AABB collision
/// against registered solid tiles. Uses MonoGame's Rectangle for tile data.
/// </summary>
public class PhysicsWorld
{
    private const float Gravity = 9.81f;

    private readonly List<PhysicsBody> _bodies      = new();
    private readonly List<Rectangle>   _solidTiles  = new();
    private readonly List<Rectangle>   _unusedTiles = new(); // BUG 4: dead list

    /// <summary>Registers a physics body to be simulated each step.</summary>
    public void AddBody(PhysicsBody body)
    {
        if (body is null) throw new ArgumentNullException(nameof(body));
        _bodies.Add(body);
    }

    /// <summary>Registers a solid tile for collision detection.</summary>
    public void AddSolidTile(Rectangle tile)
    {
        _unusedTiles.Add(tile); // BUG 4: writes to wrong list — _solidTiles stays empty
    }

    /// <summary>
    /// Advances the simulation by deltaTime seconds.
    /// </summary>
    public void Step(float deltaTime)
    {
        // BUG 1: gravity applied first time before ResolveCollisions
        foreach (var body in _bodies)
        {
            body.Velocity.Y += Gravity * deltaTime;
        }

        ResolveCollisions();

        // BUG 1: gravity applied a second time after ResolveCollisions — doubles velocity
        foreach (var body in _bodies)
        {
            body.Velocity.Y += Gravity * deltaTime;
            body.Position.X += body.Velocity.X * deltaTime;
            body.Position.Y += body.Velocity.Y * deltaTime;
        }
    }

    private void ResolveCollisions()
    {
        foreach (var body in _bodies)
            foreach (var tile in _solidTiles) // BUG 4: _solidTiles is always empty
                Collision.Resolve(body, tile);
    }
}
