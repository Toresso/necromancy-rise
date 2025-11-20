using UnityEngine;

public class DeathEnergySystem : MonoBehaviour
{
    public static DeathEnergySystem Instance;

    [Header("Resources")]
    [SerializeField] private int deathEnergy = 100;
    [SerializeField] private int bones = 20;

    [Header("Passive income")]
    [SerializeField] private float energyPerSecond = 1f;
    private float _acc;

    [Header("Altar Upgrade")]
    [SerializeField] private int altarLevel = 1;
    [SerializeField] private int altarUpgradeBaseCost = 50;
    [SerializeField] private float altarUpgradeCostGrowth = 1.6f;
    [SerializeField] private float energyPerSecondPerLevel = 0.5f;

    private void Awake()
    {
        if (Instance && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void OnEnable()  { GameEvents.AiTick += OnTick; }
    private void OnDisable() { GameEvents.AiTick -= OnTick; }

    private void OnTick(float dt)
    {
        _acc += dt * energyPerSecond;
        if (_acc >= 1f)
        {
            int add = Mathf.FloorToInt(_acc);
            _acc -= add;
            AddEnergy(add);
        }
    }

    public int GetEnergy() => deathEnergy;
    public int GetBones()  => bones;

    public void AddEnergy(int v) { if (v > 0) deathEnergy += v; }
    public void AddBones(int v)  { if (v > 0) bones += v; }

    public bool CanAfford(UnitConfig cfg)
    {
        if (!cfg) return false;
        return deathEnergy >= cfg.deathEnergyCost && bones >= cfg.bonesCost;
    }

    public bool Spend(UnitConfig cfg)
    {
        if (!cfg) return false;
        if (!CanAfford(cfg)) return false;
        deathEnergy -= cfg.deathEnergyCost;
        bones -= cfg.bonesCost;
        return true;
    }

    // === НОРМАЛЬНЫЙ API ДЛЯ UI ===
    public bool UpgradeAltar()
    {
        int cost = Mathf.RoundToInt(altarUpgradeBaseCost * Mathf.Pow(altarUpgradeCostGrowth, altarLevel - 1));
        if (deathEnergy < cost) return false;

        deathEnergy -= cost;
        altarLevel++;
        energyPerSecond += energyPerSecondPerLevel;
        return true;
    }
}
