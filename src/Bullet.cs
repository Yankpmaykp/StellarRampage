using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace StellarRampage;

/// <summary>
/// Standard projectile. Player bullets go upward, enemy bullets go downward.
/// Spread bullets use a custom velocity. Breakable bullets can be shot down by the player.
/// </summary>
public class Bullet : Projectile
{
    public bool IsBreakable { get; }

    private static readonly Color PlayerColor   = Color.Yellow;
    private static readonly Color EnemyColor    = Color.OrangeRed;
    private static readonly Color BreakableColor = Color.DeepPink;

    /// <summary>Standard straight bullet (player or enemy).</summary>
    public Bullet(Vector2 position, int damage, bool enemyFired)
        : base(
            position,
            enemyFired ? new Vector2(0, 420f) : new Vector2(0, -620f),
            damage,
            enemyFired)
    {
        Width  = 4;
        Height = 16;
    }

    /// <summary>Spread bullet with custom velocity (e.g. bullet-hell patterns).</summary>
    public Bullet(Vector2 position, int damage, bool enemyFired, Vector2 velocity, bool isBreakable = false)
        : base(position, velocity, damage, enemyFired)
    {
        Width       = 5;
        Height      = 5;
        IsBreakable = isBreakable;
    }

    public override void Draw(SpriteBatch spriteBatch, Texture2D pixel)
    {
        Color c = EnemyFired
            ? (IsBreakable ? BreakableColor : EnemyColor)
            : PlayerColor;
        spriteBatch.Draw(pixel, Bounds, c);
    }
}
