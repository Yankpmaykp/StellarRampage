using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace StellarRampage;

/// <summary>
/// The player-controlled spaceship. Aggregates Weapon, Shield and ShipStats.
/// Movement: left/right arrow keys (handled externally).
/// </summary>
public class PlayerShip : Entity
{
    public ShipStats Stats  { get; private set; }
    public Weapon    Weapon { get; private set; }
    public Shield    Shield { get; private set; }

    private const float Speed = 260f;

    public PlayerShip(Vector2 startPosition)
    {
        Position = startPosition;
        Width    = 40;
        Height   = 40;

        Weapon = new Weapon();
        Shield = new Shield();
        Stats  = new ShipStats();
        Stats.Initialize(Weapon, Shield);
    }

    public void MoveLeft(GameTime gameTime, int screenWidth)
    {
        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
        Position = new Vector2(Math.Max(Width / 2f, Position.X - Speed * dt), Position.Y);
    }

    public void MoveRight(GameTime gameTime, int screenWidth)
    {
        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
        Position = new Vector2(Math.Min(screenWidth - Width / 2f, Position.X + Speed * dt), Position.Y);
    }

    /// <summary>Fires a bullet if the weapon is ready. Returns null when unable to fire.</summary>
    public Bullet? TryShoot()
    {
        if (!Weapon.TryFire()) return null;
        return new Bullet(new Vector2(Position.X, Position.Y - Height / 2f), Weapon.Damage, false);
    }

    /// <summary>Launches a bomb if any remain. Returns null when out of bombs.</summary>
    public Bomb? TryLaunchBomb()
    {
        if (Stats.BombsRemaining <= 0) return null;
        Stats.BombsRemaining--;
        return new Bomb(new Vector2(Position.X, Position.Y - Height / 2f), Weapon.Damage * 5);
    }

    public bool TryActivateShield() => Shield.Activate();

    public void TryReload() => Weapon.StartReload();

    public float TakeDamage(float rawDamage) => Stats.TakeDamage(rawDamage);

    public override void Update(GameTime gameTime)
    {
        Weapon.Update(gameTime);
        Shield.Update(gameTime);
    }

    public override void Draw(SpriteBatch spriteBatch, Texture2D pixel)
    {
        Color body = Shield.IsActive ? Color.DeepSkyBlue : Color.LimeGreen;

        int cx = (int)Position.X;
        int cy = (int)Position.Y;

        // Ship drawn as stacked rectangles forming a rocket silhouette (nose up)
        spriteBatch.Draw(pixel, new Rectangle(cx - 4,  cy - 30, 8,  14), body);   // tip
        spriteBatch.Draw(pixel, new Rectangle(cx - 12, cy - 17, 24, 14), body);   // mid
        spriteBatch.Draw(pixel, new Rectangle(cx - 20, cy - 4,  40, 18), body);   // body
        // Engine glow
        spriteBatch.Draw(pixel, new Rectangle(cx - 16, cy + 13, 9, 6), Color.Orange);
        spriteBatch.Draw(pixel, new Rectangle(cx + 7,  cy + 13, 9, 6), Color.Orange);

        // Shield ring
        Shield.Draw(spriteBatch, pixel, Position, 42);
    }
}
