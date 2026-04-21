using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace StellarRampage;

/// <summary>
/// Full-screen vertical laser beam. Has a warning phase (pulsing thin line)
/// followed by an active phase (wide beam) that deals damage once.
/// </summary>
public class Laser
{
    public float X      { get; }
    public int   Damage { get; }

    private const float WarningDuration = 0.65f;
    private const float ActiveDuration  = 0.35f;

    private float _timer  = WarningDuration + ActiveDuration;
    private bool  _hasHit = false;
    private readonly int _sh;

    public bool IsAlive   => _timer > 0f;
    public bool IsWarning => _timer > ActiveDuration;

    public Laser(float x, int damage, int screenHeight)
    {
        X   = x;
        Damage = damage;
        _sh = screenHeight;
    }

    public void Update(GameTime gameTime) =>
        _timer = Math.Max(0f, _timer - (float)gameTime.ElapsedGameTime.TotalSeconds);

    public void Kill() => _timer = 0f;

    /// <summary>Returns true exactly once — on the first frame a player overlaps the active beam.</summary>
    public bool TryHitPlayer(Entity player)
    {
        if (IsWarning || _hasHit) return false;
        if (Math.Abs(player.Position.X - X) >= 14f + player.Width / 2f) return false;
        _hasHit = true;
        return true;
    }

    public void Draw(SpriteBatch sb, Texture2D pixel)
    {
        if (IsWarning)
        {
            float alpha = (float)(Math.Sin(_timer * 25.0) * 0.35 + 0.65);
            sb.Draw(pixel, new Rectangle((int)X - 2, 0, 4, _sh),
                new Color(1f, 0.1f, 0f, alpha));
        }
        else
        {
            float t = _timer / ActiveDuration;
            sb.Draw(pixel, new Rectangle((int)X - 14, 0, 28, _sh),
                new Color(1f, 0.2f * t, 0f, 0.85f * t));
            sb.Draw(pixel, new Rectangle((int)X - 4, 0, 8, _sh),
                new Color(1f, 1f, 0.8f, t));
        }
    }
}
