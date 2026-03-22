namespace StellarRampage;

public enum UpgradeType { Defense, Resistance, FireRate, Damage }

/// <summary>
/// Manages ship upgrades purchased with energy collected from enemies and bonuses.
/// Upgrades: Defense, Resistance, Fire Rate, Damage.
/// </summary>
public class UpgradeSystem
{
    private static readonly int[] CostPerLevel = { 50, 100, 200, 350, 500 };
    private const int MaxLevel = 5;

    private readonly ShipStats _stats;
    private readonly Weapon    _weapon;
    private readonly int[]     _levels = new int[4];

    public int TotalEnergy => _stats.UpgradePoints;

    public UpgradeSystem(ShipStats stats, Weapon weapon)
    {
        _stats  = stats;
        _weapon = weapon;
    }

    public int GetLevel(UpgradeType type) => _levels[(int)type];

    public int GetCost(UpgradeType type)
    {
        int lvl = _levels[(int)type];
        return lvl < MaxLevel ? CostPerLevel[lvl] : int.MaxValue;
    }

    public bool CanUpgrade(UpgradeType type) =>
        _levels[(int)type] < MaxLevel && _stats.UpgradePoints >= GetCost(type);

    public bool TryUpgrade(UpgradeType type)
    {
        if (!CanUpgrade(type)) return false;

        _stats.UpgradePoints -= GetCost(type);
        _levels[(int)type]++;

        switch (type)
        {
            case UpgradeType.Defense:
                _stats.Defense = Math.Min(0.75f, _stats.Defense + 0.12f);
                break;
            case UpgradeType.Resistance:
                _stats.MaxHealth     += 25f;
                _stats.CurrentHealth += 25f;
                break;
            case UpgradeType.FireRate:
                _weapon.UpgradeFireRate(0.02f);
                break;
            case UpgradeType.Damage:
                _weapon.UpgradeDamage(5);
                break;
        }
        return true;
    }

    public void AddEnergy(int amount) => _stats.UpgradePoints += amount;

    public string GetName(UpgradeType type) => type switch
    {
        UpgradeType.Defense    => "Defensa",
        UpgradeType.Resistance => "Resistencia",
        UpgradeType.FireRate   => "Velocidad de disparo",
        UpgradeType.Damage     => "Daño",
        _                      => "?"
    };

    public string GetDescription(UpgradeType type) => type switch
    {
        UpgradeType.Defense    => "Reduce el daño recibido un 12% por nivel (máx. 75%)",
        UpgradeType.Resistance => "Aumenta la vida máxima en 25 por nivel",
        UpgradeType.FireRate   => "Aumenta la velocidad de disparo en cada nivel",
        UpgradeType.Damage     => "Aumenta el daño de las balas en 5 por nivel",
        _                      => ""
    };
}
