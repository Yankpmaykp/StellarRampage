using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace StellarRampage;

/// <summary>
/// Standard laser bullet. Player bullets go upward, enemy bullets go downward.
/// </summary>
public class Bullet : Projectile
{
    private static readonly Color PlayerColor = Color.Yellow;
    private static readonly Color EnemyColor  = Color.OrangeRed;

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

    public override void Draw(SpriteBatch spriteBatch, Texture2D pixel)
    {
        spriteBatch.Draw(pixel, Bounds, EnemyFired ? EnemyColor : PlayerColor);
    }
}
