using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace StellarRampage;

/// <summary>
/// Bomb fired by the player. Travels upward and explodes on contact with an enemy,
/// dealing area damage to all enemies within ExplosionRadius.
/// </summary>
public class Bomb : Projectile
{
    public float ExplosionRadius { get; } = 130f;

    public Bomb(Vector2 position, int damage)
        : base(position, new Vector2(0, -280f), damage, false)
    {
        Width  = 14;
        Height = 14;
    }

    public override void Draw(SpriteBatch spriteBatch, Texture2D pixel)
    {
        int s  = Width / 2;
        int cx = (int)Position.X;
        int cy = (int)Position.Y;

        // Cross shape approximating a sphere
        spriteBatch.Draw(pixel, new Rectangle(cx - s, cy - s / 2, s * 2, s), Color.OrangeRed);
        spriteBatch.Draw(pixel, new Rectangle(cx - s / 2, cy - s, s, s * 2), Color.OrangeRed);
        // Bright core
        spriteBatch.Draw(pixel, new Rectangle(cx - s / 2, cy - s / 2, s, s), Color.Yellow);
    }
}
