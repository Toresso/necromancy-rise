using UnityEngine;
using UnityEngine.AI;

public class Altar : MonoBehaviour
{
    [Header("Spawn")]
    public Transform spawnPoint;          // если null — возьмем позицию алтаря
    public float spawnRadius = 1.5f;      // разброс вокруг точки
    public LayerMask groundMask = ~0;

    [Header("Teams")]
    public UnitTeam summonedTeam = UnitTeam.Minion;

    public bool TrySummon(GameObject unitPrefab, UnitConfig config)
    {
        if (!unitPrefab || !config) return false;
        if (!DeathEnergySystem.Instance || !DeathEnergySystem.Instance.Spend(config))
            return false;

        Vector3 basePos = spawnPoint ? spawnPoint.position : transform.position;
        Vector3 pos = FindSpawnOnNavMesh(basePos, spawnRadius);
        Quaternion rot = Quaternion.Euler(0, Random.Range(0, 360f), 0);

        var go = Instantiate(unitPrefab, pos, rot);

        // Навешиваем UnitIdentity
        var id = go.GetComponent<UnitIdentity>();
        if (!id) id = go.AddComponent<UnitIdentity>();
        id.team = summonedTeam;

        // Конфиг на BaseAI, если есть
        var ai = go.GetComponent<BaseAI>();
        if (ai) ai.config = config;

        // Жизненный цикл для временных
        if (config.isTemporary && config.lifetimeSeconds > 0f)
        {
            go.AddComponent<TemporaryLifetime>().Init(config.lifetimeSeconds);
        }

        return true;
    }

    private Vector3 FindSpawnOnNavMesh(Vector3 center, float radius)
    {
        Vector3 rnd = center + Random.insideUnitSphere * radius;
        rnd.y = center.y;

        if (NavMesh.SamplePosition(rnd, out var hit, radius + 1.0f, NavMesh.AllAreas))
            return hit.position;

        // fallback: центр
        return center;
    }
}

public class TemporaryLifetime : MonoBehaviour
{
    private float timeLeft;

    public void Init(float seconds) => timeLeft = Mathf.Max(0.1f, seconds);

    private void Update()
    {
        timeLeft -= Time.deltaTime;
        if (timeLeft <= 0f) Destroy(gameObject);
    }
}
