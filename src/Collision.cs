using Microsoft.Xna.Framework;

namespace PlatformerEngine;

/// <summary>
/// AABB collision detection and resolution using MonoGame Rectangle.
/// BUG 2: Resolves BOTH axes simultaneously instead of axis of minimum penetration only.
/// </summary>
public static class Collision
{
    /// <summary>Tests whether a PhysicsBody overlaps a Rectangle tile.</summary>
    public static bool Overlaps(PhysicsBody body, Rectangle tile)
    {
        return body.Position.X < tile.X + tile.Width
            && body.Right      > tile.X
            && body.Position.Y < tile.Y + tile.Height
            && body.Bottom     > tile.Y;
    }

    /// <summary>
    /// Resolves overlap between a PhysicsBody and a solid Rectangle tile.
    /// BUG 2: resolves both X and Y axes — player stops at wrong position.
    /// </summary>
    public static void Resolve(PhysicsBody body, Rectangle tile)
    {
        if (!Overlaps(body, tile))
            return;

        float overlapLeft  = body.Right  - tile.X;
        float overlapRight = (tile.X + tile.Width)  - body.Position.X;
        float overlapTop   = body.Bottom - tile.Y;
        float overlapDown  = (tile.Y + tile.Height) - body.Position.Y;

        // BUG 2: always resolves both axes instead of minimum penetration only
        if (overlapLeft < overlapRight)
            body.Position.X -= overlapLeft;
        else
            body.Position.X += overlapRight;

        if (overlapTop < overlapDown)
            body.Position.Y -= overlapTop;
        else
            body.Position.Y += overlapDown;

        body.Velocity.X = 0f;
        body.Velocity.Y = 0f;
    }
}
