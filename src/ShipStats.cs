namespace StellarRampage;

/// <summary>
/// Aggregates all numerical stats of the player ship.
/// Also handles damage calculation with defense and resistance.
/// </summary>
public class ShipStats
{
    public float MaxHealth     { get; set; } = 100f;
    public float CurrentHealth { get; set; }
    /// <summary>Proportional damage reduction (0.0 – 0.80).</summary>
    public float Defense       { get; set; } = 0f;
    /// <summary>Flat damage reduction applied after Defense.</summary>
    public float Resistance    { get; set; } = 0f;
    public int   UpgradePoints { get; set; } = 0;   // energy collected from enemies
    public int   BombsRemaining { get; set; } = 3;
    public int   MaxBombs      { get; set; } = 3;

    // Proxies read from attached components
    public int   WeaponDamage => _weapon?.Damage    ?? 10;
    public float FireRate     => _weapon != null    ? 1f / _weapon.FireCooldown : 0f;
    public int   CurrentAmmo  => _weapon?.Ammo      ?? 0;
    public int   MaxAmmo      => _weapon?.MaxAmmo   ?? 0;
    public bool  IsReloading  => _weapon?.IsReloading ?? false;
    public bool  ShieldActive => _shield?.IsActive  ?? false;
    public float ShieldCooldown => _shield?.Cooldown ?? 8f;

    private Weapon? _weapon;
    private Shield? _shield;

    public void Initialize(Weapon weapon, Shield shield)
    {
        _weapon        = weapon;
        _shield        = shield;
        CurrentHealth  = MaxHealth;
    }

    public bool IsAlive => CurrentHealth > 0f;

    /// <summary>
    /// Applies damage with defence/resistance mitigation.
    /// Returns 0 if the shield is active.
    /// </summary>
    public float TakeDamage(float rawDamage)
    {
        if (ShieldActive) return 0f;
        float mitigated = rawDamage * (1f - Defense) - Resistance;
        float actual    = Math.Max(1f, mitigated);
        CurrentHealth   = Math.Max(0f, CurrentHealth - actual);
        return actual;
    }

    public void Heal(float amount) =>
        CurrentHealth = Math.Min(MaxHealth, CurrentHealth + amount);
}
