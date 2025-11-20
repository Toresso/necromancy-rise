using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemySpawner : MonoBehaviour
{
    public static EnemySpawner Instance;

    [Header("Wave Definition")]
    public WaveDef waveDef;                   // ScriptableObject с волнами

    [Header("Spawn Settings")]
    public bool spawnOnDomainPerimeter = false;
    public Transform centerPoint;             // если null — используем transform.position
    public float spawnRadius = 12f;           // используется когда не по периметру
    public float ySpawnOffset = 0f;           // на случай, если нужна подстройка по Y

    [Header("Runtime")]
    [SerializeField] private int irritationLevel = 0;  // растет со временем/событиями
    private bool _spawning;

    public int IrritationLevel => irritationLevel;

    private void Awake()
    {
        if (Instance && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void OnEnable()
    {
        if (waveDef && !_spawning)
        {
            StartCoroutine(SpawnLoop());
        }
    }

    private void OnDisable()
    {
        _spawning = false;
        StopAllCoroutines();
    }

    public void IncreaseIrritation(int delta = 1)
    {
        irritationLevel = Mathf.Max(0, irritationLevel + delta);
    }

    private IEnumerator SpawnLoop()
    {
        if (!waveDef)
        {
            Debug.LogError("[EnemySpawner] WaveDef not assigned.");
            yield break;
        }

        _spawning = true;

        for (int w = 0; w < waveDef.waves.Count && _spawning; w++)
        {
            var wave = waveDef.waves[w];

            // Задержка перед волной
            if (wave.delayBeforeWave > 0)
                yield return new WaitForSeconds(wave.delayBeforeWave);

            // Несколько групп в волне
            int groups = Mathf.Max(1, wave.groups);
            for (int g = 0; g < groups && _spawning; g++)
            {
                int count = Mathf.Max(0, wave.countPerGroup + Mathf.RoundToInt(wave.countPerGroupPerIrritation * irritationLevel));
                float spread = Mathf.Max(0f, wave.spreadRadius);

                for (int i = 0; i < count && _spawning; i++)
                {
                    SpawnOne(wave.enemyPrefab, spread, wave.unitConfigOverride);
                    if (wave.spawnInterval > 0f)
                        yield return new WaitForSeconds(wave.spawnInterval);
                }

                if (wave.delayBetweenGroups > 0f)
                    yield return new WaitForSeconds(wave.delayBetweenGroups);
            }

            // Рост раздражения по итогу волны
            if (wave.irritationGainAfterWave != 0)
                IncreaseIrritation(wave.irritationGainAfterWave);
        }

        _spawning = false;
    }

    private void SpawnOne(GameObject prefab, float spread, UnitConfig overrideConfig)
    {
        if (!prefab)
        {
            Debug.LogWarning("[EnemySpawner] Missing enemy prefab in wave.");
            return;
        }

        Vector3 basePos = centerPoint ? centerPoint.position : transform.position;
        Vector3 pos;

        if (spawnOnDomainPerimeter && DomainManager.Instance)
        {
            // Берем точку на периметре домена
            float angle = Random.Range(0f, 360f);
            Vector3 perim = DomainManager.Instance.GetPointOnPerimeter(angle, basePos.y + ySpawnOffset);
            pos = perim + Random.insideUnitSphere * spread;
            pos.y = perim.y;
        }
        else
        {
            float radius = Mathf.Max(spawnRadius, spread);
            pos = basePos + Random.insideUnitSphere * radius;
            pos.y = basePos.y + ySpawnOffset;
        }

        // Привязываем к навмешу
        if (NavMesh.SamplePosition(pos, out var hit, Mathf.Max(1.5f, spawnRadius + spread), NavMesh.AllAreas))
        {
            pos = hit.position;
        }

        Quaternion rot = Quaternion.Euler(0, Random.Range(0, 360f), 0);
        var go = Instantiate(prefab, pos, rot);

        // Идентичность юнита
        var id = go.GetComponent<UnitIdentity>();
        if (!id) id = go.AddComponent<UnitIdentity>();
        id.team = UnitTeam.Enemy;

        // Конфиг AI (если есть BaseAI)
        if (overrideConfig)
        {
            var ai = go.GetComponent<BaseAI>();
            if (ai) ai.config = overrideConfig;
        }
    }
}
