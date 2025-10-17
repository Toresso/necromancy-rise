using UnityEngine;
using TMPro;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab; // Префаб врага
    public float spawnInterval = 10f; // Базовый интервал спавна (сек)
    public float spawnRadius = 10f; // Радиус спавна (на границе домена)
    public TMP_Text enemyCountText; // UI текст для числа врагов
    public TMP_Text irritationText; // UI текст для раздражения
    public float irritationLevel = 0f; // Уровень раздражения (0-100)
    public float irritationPerEnemy = 10f; // Уменьшение раздражения за врага
    public float irritationIncrease = 20f; // Увеличение раздражения по действию
    public float minSpawnInterval = 2f; // Минимальный интервал спавна

    private float nextSpawnTime; // Время следующего спавна
    private int activeEnemies; // Текущее число врагов

    void Start()
    {
        // Первый спавн и инициализация
        nextSpawnTime = Time.time + GetSpawnInterval();
        SpawnEnemy();
        UpdateEnemyCountUI();
        UpdateIrritationUI();
        Debug.Log("Spawner initialized, Irritation: " + irritationLevel);
    }

    void Update()
    {
        // Спавн врага по таймеру
        if (Time.time >= nextSpawnTime)
        {
            SpawnEnemy();
            nextSpawnTime = Time.time + GetSpawnInterval();
        }
    }

    private void SpawnEnemy()
    {
        float angle = Random.Range(0f, 2f * Mathf.PI);
        Vector3 spawnPosition = new Vector3(
            spawnRadius * Mathf.Cos(angle),
            0.5f,
            spawnRadius * Mathf.Sin(angle)
        );
        GameObject enemy = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
        EnemyAI enemyAI = enemy.GetComponent<EnemyAI>();
        if (enemyAI != null)
        {
            enemyAI.altarTarget = GameObject.Find("Altar").transform;
            // Фикс: Устанавливаем актуальные границы из DomainManager
            DomainManager domainManager = FindObjectOfType<DomainManager>();
            if (domainManager != null)
            {
                enemyAI.boundaryX = domainManager.currentDomainSize;
                enemyAI.boundaryZ = domainManager.currentDomainSize;
                Debug.Log("New enemy boundaries set to: " + domainManager.currentDomainSize);
            }
        }
        activeEnemies++;
        UpdateEnemyCountUI();
        Debug.Log("Enemy spawned at: " + spawnPosition + ", Active enemies: " + activeEnemies);
    }

    public void EnemyDestroyed()
    {
        activeEnemies = Mathf.Max(0, activeEnemies - 1);
        irritationLevel = Mathf.Max(0f, irritationLevel - irritationPerEnemy);
        UpdateEnemyCountUI();
        UpdateIrritationUI();
        // Награда: +5 энергии смерти за врага
        DeathEnergySystem energySystem = FindObjectOfType<DeathEnergySystem>();
        if (energySystem != null)
        {
            energySystem.currentEnergy += 10f;
            energySystem.bones += 5f;
            energySystem.UpdateUI();
            Debug.Log("Reward: +10 Death Energy and +5 bones for destroying enemy.");
        }
        Debug.Log("Enemy destroyed, Active enemies: " + activeEnemies + ", Irritation: " + irritationLevel);
    }

    public void IncreaseIrritation()
    {
        // Увеличение раздражения (для вылазок, вызывается извне)
        irritationLevel = Mathf.Min(100f, irritationLevel + irritationIncrease);
        UpdateIrritationUI();
        Debug.Log("Irritation increased to: " + irritationLevel);
    }

    private float GetSpawnInterval()
    {
        // Интервал спавна зависит от раздражения
        float interval = spawnInterval * (1f - irritationLevel / 100f);
        return Mathf.Max(minSpawnInterval, interval);
    }

    private void UpdateEnemyCountUI()
    {
        if (enemyCountText != null)
        {
            enemyCountText.text = "Enemies: " + activeEnemies;
        }
    }

    private void UpdateIrritationUI()
    {
        if (irritationText != null)
        {
            irritationText.text = "Irritation: " + Mathf.FloorToInt(irritationLevel);
        }
    }
}