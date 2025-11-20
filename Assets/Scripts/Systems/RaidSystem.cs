using UnityEngine;

public class RaidSystem : MonoBehaviour
{
    public static RaidSystem Instance;

    [Header("Rewards")]
    [SerializeField] private int energyReward = 25;
    [SerializeField] private int bonesReward = 5;

    [Header("Aggression")]
    [SerializeField] private int aggressionGain = 3;

    private void Awake()
    {
        if (Instance && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    public bool StartRaid()
    {
        var res = DeathEnergySystem.Instance;
        if (!res) return false;

        res.AddEnergy(energyReward);
        res.AddBones(bonesReward);

        if (AggressionSystem.Instance)
            AggressionSystem.Instance.Increase(aggressionGain);

        // TODO: EventDirector.Publish(new RaidResolved(...));
        return true;
    }
}
