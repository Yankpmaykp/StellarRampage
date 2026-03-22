using Microsoft.Xna.Framework;

namespace StellarRampage;

/// <summary>
/// Manages the player's weapon: ammo, fire rate, reloading and damage.
/// </summary>
public class Weapon
{
    public int   Ammo         { get; private set; }
    public int   MaxAmmo      { get; private set; } = 10;
    public bool  IsReloading  { get; private set; }
    public float ReloadTime   { get; private set; } = 2f;
    public float FireCooldown { get; private set; } = 0.15f;  // seconds between shots
    public int   Damage       { get; private set; } = 10;

    public bool  CanFire          => !IsReloading && Ammo > 0 && _fireCooldownTimer <= 0f;
    public float ReloadProgress   => IsReloading ? 1f - (_reloadTimer / ReloadTime) : 1f;

    private float _reloadTimer       = 0f;
    private float _fireCooldownTimer = 0f;

    public Weapon() => Ammo = MaxAmmo;

    public void Update(GameTime gameTime)
    {
        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;

        if (IsReloading)
        {
            _reloadTimer -= dt;
            if (_reloadTimer <= 0f)
            {
                IsReloading = false;
                Ammo        = MaxAmmo;
            }
        }

        if (_fireCooldownTimer > 0f)
            _fireCooldownTimer -= dt;
    }

    /// <summary>Attempts to fire. Returns true if a shot was actually fired.</summary>
    public bool TryFire()
    {
        if (!CanFire) return false;
        Ammo--;
        _fireCooldownTimer = FireCooldown;
        if (Ammo == 0) StartReload();
        return true;
    }

    /// <summary>Starts a reload if not already reloading and not at full ammo.</summary>
    public void StartReload()
    {
        if (IsReloading || Ammo == MaxAmmo) return;
        IsReloading  = true;
        _reloadTimer = ReloadTime;
    }

    /// <summary>Forces a reload even at full ammo (used by the tutorial demo).</summary>
    public void ForceReload()
    {
        if (IsReloading) return;
        Ammo        = 0;
        IsReloading  = true;
        _reloadTimer = ReloadTime;
    }

    // Upgrade helpers
    public void UpgradeFireRate(float reduction) =>
        FireCooldown = Math.Max(0.05f, FireCooldown - reduction);

    public void UpgradeDamage(int bonus) => Damage += bonus;

    public void UpgradeMaxAmmo(int bonus)
    {
        MaxAmmo += bonus;
        Ammo    += bonus;
    }
}
