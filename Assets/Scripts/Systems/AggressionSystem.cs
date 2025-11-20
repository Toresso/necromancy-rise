using UnityEngine;

public class AggressionSystem : MonoBehaviour
{
    public static AggressionSystem Instance;

    [SerializeField] private int aggression = 0;
    public int Value => aggression;

    private void Awake()
    {
        if (Instance && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    public void Increase(int v)
    {
        if (v > 0) aggression += v;
        // TODO: GameEvents.AggressionChanged?.Invoke(aggression);
    }

    public void Decrease(int v)
    {
        if (v > 0) aggression = Mathf.Max(0, aggression - v);
        // TODO: GameEvents.AggressionChanged?.Invoke(aggression);
    }
}
