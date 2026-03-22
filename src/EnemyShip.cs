using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace StellarRampage;

public enum EnemyType { Basic, Fast, Heavy, Boss }

/// <summary>
/// Enemy spaceship that descends from the top of the screen.
/// Each EnemyType has different stats; all scale with a difficulty multiplier.
/// </summary>
public class EnemyShip : Entity
{
    public EnemyType Type        { get; private set; }
    public float     Health      { get; private set; }
    public float     MaxHealth   { get; private set; }
    public int       EnergyDrop  { get; private set; }
    public int       ScoreValue  { get; private set; }

    private float _verticalSpeed;
    private float _fireInterval;
    private float _fireCooldown;
    private float _wobbleTimer;
    private float _wobbleSpeed;
    private float _wobbleAmplitude;

    private static readonly Random Rng = new();

    public EnemyShip(Vector2 position, EnemyType type, float difficultyMultiplier = 1f)
    {
        Position = position;
        Type     = type;
        Configure(type, difficultyMultiplier);
    }

    private void Configure(EnemyType type, float d)
    {
        switch (type)
        {
            case EnemyType.Basic:
                MaxHealth        = 20f * d;
                _verticalSpeed   = 60f  * d;
                _fireInterval    = 2.4f / d;
                _wobbleAmplitude = 35f  * d;
                _wobbleSpeed     = 1.2f;
                EnergyDrop       = 15;
                ScoreValue       = 100;
                Width = 36; Height = 36;
                break;

            case EnemyType.Fast:
                MaxHealth        = 12f * d;
                _verticalSpeed   = 130f * d;
                _fireInterval    = 1.4f / d;
                _wobbleAmplitude = 70f  * d;
                _wobbleSpeed     = 2.5f;
                EnergyDrop       = 20;
                ScoreValue       = 150;
                Width = 26; Height = 26;
                break;

            case EnemyType.Heavy:
                MaxHealth        = 80f * d;
                _verticalSpeed   = 35f * d;
                _fireInterval    = 3f  / d;
                _wobbleAmplitude = 15f * d;
                _wobbleSpeed     = 0.6f;
                EnergyDrop       = 50;
                ScoreValue       = 250;
                Width = 52; Height = 50;
                break;

            case EnemyType.Boss:
                MaxHealth        = 450f * d;
                _verticalSpeed   = 22f  * d;
                _fireInterval    = 0.9f / d;
                _wobbleAmplitude = 50f  * d;
                _wobbleSpeed     = 1.8f;
                EnergyDrop       = 200;
                ScoreValue       = 1000;
                Width = 80; Height = 70;
                break;
        }

        Health       = MaxHealth;
        _fireCooldown = _fireInterval * (float)Rng.NextDouble(); // stagger initial fire
        _wobbleTimer  = (float)(Rng.NextDouble() * Math.PI * 2);
    }

    public void TakeDamage(float damage)
    {
        Health -= damage;
        if (Health <= 0) Kill();
    }

    public override void Update(GameTime gameTime)
    {
        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
        _wobbleTimer  += dt * _wobbleSpeed;
        _fireCooldown -= dt;

        float wobbleX = (float)Math.Sin(_wobbleTimer) * _wobbleAmplitude * dt;
        Position = new Vector2(
            Math.Clamp(Position.X + wobbleX, Width / 2f, 800 - Width / 2f),
            Position.Y + _verticalSpeed * dt);

        if (Position.Y > 720) Kill();
    }

    /// <summary>Returns true (and resets the cooldown) when the enemy should fire.</summary>
    public bool ShouldFire()
    {
        if (_fireCooldown > 0) return false;
        _fireCooldown = _fireInterval;
        return true;
    }

    public Bullet CreateBullet() =>
        new Bullet(
            new Vector2(Position.X, Position.Y + Height / 2f),
            Type == EnemyType.Boss ? 25 : Type == EnemyType.Heavy ? 15 : 10,
            true);

    public override void Draw(SpriteBatch spriteBatch, Texture2D pixel)
    {
        Color color = Type switch
        {
            EnemyType.Basic  => Color.OrangeRed,
            EnemyType.Fast   => Color.HotPink,
            EnemyType.Heavy  => new Color(160, 30, 30),
            EnemyType.Boss   => Color.Purple,
            _                => Color.Red
        };

        int cx = (int)Position.X;
        int cy = (int)Position.Y;
        int hw = Width  / 2;
        int hh = Height / 2;

        // Enemy ship pointing downward (mirror of player)
        spriteBatch.Draw(pixel, new Rectangle(cx - hw,     cy - hh,     Width,     hh / 2), color); // body
        spriteBatch.Draw(pixel, new Rectangle(cx - hw / 2, cy - hh / 4, Width / 2, hh / 2), color); // mid
        spriteBatch.Draw(pixel, new Rectangle(cx - 4,      cy + hh / 3, 8,         hh / 2), color); // tip (down)
        // Engine nozzles (top)
        spriteBatch.Draw(pixel, new Rectangle(cx - hw + 4, cy - hh, 7, 5), Color.YellowGreen);
        spriteBatch.Draw(pixel, new Rectangle(cx + hw - 11, cy - hh, 7, 5), Color.YellowGreen);

        // Health bar (only when damaged)
        if (Health < MaxHealth)
        {
            float ratio = Health / MaxHealth;
            spriteBatch.Draw(pixel, new Rectangle(cx - hw, cy - hh - 9, Width, 4), Color.DarkRed);
            spriteBatch.Draw(pixel, new Rectangle(cx - hw, cy - hh - 9, (int)(Width * ratio), 4), Color.LimeGreen);
        }
    }
}
