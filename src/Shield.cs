using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace StellarRampage;

/// <summary>
/// Time-limited energy shield component attached to the player ship.
/// Blocks all damage while active. Has a cooldown between uses.
/// </summary>
public class Shield
{
    public bool  IsActive         { get; private set; }
    public float Duration         { get; private set; } = 3f;   // seconds shield stays up
    public float Cooldown         { get; private set; } = 8f;   // seconds before reuse
    public bool  IsOnCooldown     => _cooldownTimer > 0f;
    public float RemainingCooldown => _cooldownTimer;
    public float RemainingDuration => _activeTimer;

    private float _activeTimer   = 0f;
    private float _cooldownTimer = 0f;

    public bool Activate()
    {
        if (IsActive || IsOnCooldown) return false;
        IsActive    = true;
        _activeTimer = Duration;
        return true;
    }

    public void Update(GameTime gameTime)
    {
        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;

        if (IsActive)
        {
            _activeTimer -= dt;
            if (_activeTimer <= 0f)
            {
                IsActive      = false;
                _cooldownTimer = Cooldown;
            }
        }
        else if (_cooldownTimer > 0f)
        {
            _cooldownTimer = Math.Max(0f, _cooldownTimer - dt);
        }
    }

    public void ApplyUpgrade(float durationBonus, float cooldownReduction)
    {
        Duration += durationBonus;
        Cooldown  = Math.Max(2f, Cooldown - cooldownReduction);
    }

    /// <summary>Draws a rectangular shield glow around the player.</summary>
    public void Draw(SpriteBatch spriteBatch, Texture2D pixel, Vector2 center, int radius)
    {
        if (!IsActive) return;

        var r     = new Rectangle((int)center.X - radius, (int)center.Y - radius, radius * 2, radius * 2);
        var color = new Color(30, 120, 255, 90);

        spriteBatch.Draw(pixel, new Rectangle(r.X, r.Y,          r.Width, 3), color);
        spriteBatch.Draw(pixel, new Rectangle(r.X, r.Bottom - 3, r.Width, 3), color);
        spriteBatch.Draw(pixel, new Rectangle(r.X,     r.Y, 3, r.Height), color);
        spriteBatch.Draw(pixel, new Rectangle(r.Right - 3, r.Y, 3, r.Height), color);
    }
}
