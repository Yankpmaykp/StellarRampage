using System;
using Microsoft.Xna.Framework;

namespace StellarRampage;

/// <summary>
/// Player dash ability: brief invincibility + high-speed burst, with cooldown.
/// Activate with Z while holding a movement direction.
/// </summary>
public class Dodge
{
    public const float CooldownTime = 5f;
    public const float DashDuration = 0.15f;
    public const float DashSpeed    = 900f;

    public bool  IsActive          => _dashTimer     > 0f;
    public bool  IsOnCooldown      => _cooldownTimer > 0f;
    public float RemainingCooldown => _cooldownTimer;

    private float _dashTimer      = 0f;
    private float _cooldownTimer  = 0f;
    private float _dashDirX       = 0f;

    /// <summary>Returns false when on cooldown or already dashing.</summary>
    public bool Activate(float directionX)
    {
        if (IsActive || IsOnCooldown) return false;
        _dashDirX      = (float)Math.Sign(directionX);
        _dashTimer     = DashDuration;
        _cooldownTimer = CooldownTime;
        return true;
    }

    public void Update(GameTime gameTime)
    {
        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
        _dashTimer     = Math.Max(0f, _dashTimer     - dt);
        _cooldownTimer = Math.Max(0f, _cooldownTimer - dt);
    }

    public float GetDashVelocityX() => IsActive ? _dashDirX * DashSpeed : 0f;
}
