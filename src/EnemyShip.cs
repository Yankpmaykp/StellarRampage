using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace StellarRampage;

public enum EnemyType  { Basic, Fast, Heavy, Shooter, Boss }
public enum AttackType { None, Bullet, Spread, Laser }

/// <summary>
/// Enemy spaceship descending from the top. Attack patterns vary by type:
/// Basic/Fast → single bullet; Heavy → bullet or laser; Shooter → breakable bullet-hell spread;
/// Boss → rotating pattern (bullet → spread → laser → spread).
/// </summary>
public class EnemyShip : Entity
{
    public EnemyType Type       { get; private set; }
    public float     Health     { get; private set; }
    public float     MaxHealth  { get; private set; }
    public int       EnergyDrop { get; private set; }
    public int       ScoreValue { get; private set; }

    /// <summary>True during the frame this enemy passed the bottom edge.</summary>
    public bool ReachedBottom { get; private set; }

    public int LaserDamage => Type == EnemyType.Boss ? 40 : 22;

    private float _verticalSpeed;
    private float _fireInterval;
    private float _fireCooldown;
    private float _wobbleTimer;
    private float _wobbleSpeed;
    private float _wobbleAmplitude;
    private int   _attackPhase;   // Boss only: cycles through attack patterns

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
                MaxHealth = 20f * d;   _verticalSpeed = 60f  * d;
                _fireInterval = 2.4f / d; _wobbleAmplitude = 35f * d; _wobbleSpeed = 1.2f;
                EnergyDrop = 15;  ScoreValue = 100;
                Width = 36; Height = 36;
                break;

            case EnemyType.Fast:
                MaxHealth = 12f * d;   _verticalSpeed = 130f * d;
                _fireInterval = 1.4f / d; _wobbleAmplitude = 70f * d; _wobbleSpeed = 2.5f;
                EnergyDrop = 20;  ScoreValue = 150;
                Width = 26; Height = 26;
                break;

            case EnemyType.Heavy:
                MaxHealth = 80f * d;   _verticalSpeed = 35f  * d;
                _fireInterval = 3f  / d; _wobbleAmplitude = 15f * d; _wobbleSpeed = 0.6f;
                EnergyDrop = 50;  ScoreValue = 250;
                Width = 52; Height = 50;
                break;

            case EnemyType.Shooter:
                MaxHealth = 30f * d;   _verticalSpeed = 65f  * d;
                _fireInterval = 2.0f / d; _wobbleAmplitude = 45f * d; _wobbleSpeed = 1.6f;
                EnergyDrop = 35;  ScoreValue = 200;
                Width = 32; Height = 32;
                break;

            case EnemyType.Boss:
                MaxHealth = 500f * d;  _verticalSpeed = 20f  * d;
                _fireInterval = 1.1f / d; _wobbleAmplitude = 55f * d; _wobbleSpeed = 1.8f;
                EnergyDrop = 250; ScoreValue = 1500;
                Width = 80; Height = 70;
                break;
        }

        Health        = MaxHealth;
        _fireCooldown = _fireInterval * (float)Rng.NextDouble();
        _wobbleTimer  = (float)(Rng.NextDouble() * Math.PI * 2);
    }

    public void TakeDamage(float damage)
    {
        Health -= damage;
        if (Health <= 0) Kill();
    }

    public override void Update(GameTime gameTime)
    {
        ReachedBottom = false;
        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
        _wobbleTimer  += dt * _wobbleSpeed;
        _fireCooldown -= dt;

        float wobbleX = (float)Math.Sin(_wobbleTimer) * _wobbleAmplitude * dt;
        Position = new Vector2(
            Math.Clamp(Position.X + wobbleX, Width / 2f, 800 - Width / 2f),
            Position.Y + _verticalSpeed * dt);

        if (Position.Y > 720) { ReachedBottom = true; Kill(); }
    }

    /// <summary>
    /// Polls the fire cooldown. Returns the attack type to execute this frame, or None.
    /// Resets the cooldown automatically when firing.
    /// </summary>
    public AttackType PollAttack()
    {
        if (_fireCooldown > 0) return AttackType.None;
        _fireCooldown = _fireInterval;

        return Type switch
        {
            EnemyType.Shooter => AttackType.Spread,
            EnemyType.Boss    => NextBossAttack(),
            EnemyType.Heavy   => Rng.NextDouble() < 0.35 ? AttackType.Laser : AttackType.Bullet,
            _                 => AttackType.Bullet,
        };
    }

    private AttackType NextBossAttack()
    {
        var atk = _attackPhase switch
        {
            0 => AttackType.Bullet,
            1 => AttackType.Spread,
            2 => AttackType.Laser,
            3 => AttackType.Spread,
            _ => AttackType.Bullet,
        };
        _attackPhase = (_attackPhase + 1) % 4;
        return atk;
    }

    public Bullet CreateBullet()
    {
        int dmg = Type switch
        {
            EnemyType.Boss   => 25,
            EnemyType.Heavy  => 15,
            _                => 10,
        };
        return new Bullet(new Vector2(Position.X, Position.Y + Height / 2f), dmg, true);
    }

    /// <summary>Fires a fan of bullets. Shooter bullets are breakable by player shots.</summary>
    public List<Bullet> CreateBulletSpread()
    {
        bool isBoss     = Type == EnemyType.Boss;
        int  count      = isBoss ? 7 : 5;
        float halfAngle = isBoss ? 40f : 35f;
        int  dmg        = isBoss ? 12 : 8;
        bool breakable  = !isBoss;
        float speed     = 360f;

        var  bullets    = new List<Bullet>(count);
        float step      = count > 1 ? MathHelper.ToRadians(halfAngle * 2f) / (count - 1) : 0f;
        float startAngle = MathHelper.PiOver2 - MathHelper.ToRadians(halfAngle);

        for (int i = 0; i < count; i++)
        {
            float angle = startAngle + step * i;
            var   vel   = new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle)) * speed;
            bullets.Add(new Bullet(new Vector2(Position.X, Position.Y + Height / 2f),
                dmg, true, vel, breakable));
        }
        return bullets;
    }

    public override void Draw(SpriteBatch spriteBatch, Texture2D pixel)
    {
        Color color = Type switch
        {
            EnemyType.Basic   => Color.OrangeRed,
            EnemyType.Fast    => Color.HotPink,
            EnemyType.Heavy   => new Color(160, 30, 30),
            EnemyType.Shooter => Color.MediumPurple,
            EnemyType.Boss    => Color.Purple,
            _                 => Color.Red
        };

        int cx = (int)Position.X;
        int cy = (int)Position.Y;
        int hw = Width  / 2;
        int hh = Height / 2;

        spriteBatch.Draw(pixel, new Rectangle(cx - hw,     cy - hh,     Width,     hh / 2), color);
        spriteBatch.Draw(pixel, new Rectangle(cx - hw / 2, cy - hh / 4, Width / 2, hh / 2), color);
        spriteBatch.Draw(pixel, new Rectangle(cx - 4,      cy + hh / 3, 8,         hh / 2), color);
        spriteBatch.Draw(pixel, new Rectangle(cx - hw + 4, cy - hh, 7, 5), Color.YellowGreen);
        spriteBatch.Draw(pixel, new Rectangle(cx + hw - 11, cy - hh, 7, 5), Color.YellowGreen);

        if (Type == EnemyType.Boss)
            spriteBatch.Draw(pixel, new Rectangle(cx - hw / 2, cy, hw, hh / 3), new Color(120, 0, 180));

        if (Health < MaxHealth)
        {
            float ratio = Health / MaxHealth;
            spriteBatch.Draw(pixel, new Rectangle(cx - hw, cy - hh - 9, Width, 4), Color.DarkRed);
            spriteBatch.Draw(pixel, new Rectangle(cx - hw, cy - hh - 9, (int)(Width * ratio), 4), Color.LimeGreen);
        }
    }
}
