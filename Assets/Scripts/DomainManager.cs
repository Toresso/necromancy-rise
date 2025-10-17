using UnityEngine;
using TMPro;

public class DomainManager : MonoBehaviour
{
    public DeathEnergySystem deathEnergySystem; // Ссылка на систему энергии
    public EnemySpawner enemySpawner; // Ссылка на спавнер врагов
    public GameObject domainFloor; // Пол домена (Plane)
    public float currentDomainSize = 10f; // Текущий размер домена (± по X/Z)
    public float domainSizeIncrement = 5f; // Увеличение размера
    public float expandCost = 50f; // Стоимость расширения (редкие ресурсы)
    public TMP_Text domainSizeText; // UI текст для размера домена
    private int expansionLevel = 0; // Уровень расширения

    void Start()
    {
        UpdateDomainSizeUI();
        Debug.Log("Domain initialized with size: " + currentDomainSize);
    }

    public bool ExpandDomain()
    {
        if (deathEnergySystem == null || deathEnergySystem.rareResources < expandCost)
        {
            Debug.Log("Not enough rare resources to expand domain! Current: " + (deathEnergySystem != null ? deathEnergySystem.rareResources : 0));
            return false;
        }

        deathEnergySystem.rareResources -= expandCost;
        expansionLevel++;
        currentDomainSize += domainSizeIncrement;

        if (domainFloor != null)
        {
            domainFloor.transform.localScale = new Vector3(currentDomainSize / 5f, 1f, currentDomainSize / 5f);
            Debug.Log("Domain floor scaled to: " + domainFloor.transform.localScale);
        }

        if (enemySpawner != null)
        {
            enemySpawner.spawnRadius = currentDomainSize;
            Debug.Log("EnemySpawner spawnRadius updated to: " + currentDomainSize);
        }

        // Обновление границ для существующих юнитов
        UpdateSkeletonBoundaries();
        UpdateEnemyBoundaries();

        UpdateDomainSizeUI();
        Debug.Log("Domain expanded! New size: " + currentDomainSize + ", Level: " + expansionLevel);
        return true;
    }

    private void UpdateDomainSizeUI()
    {
        if (domainSizeText != null)
        {
            domainSizeText.text = "Domain Size: " + Mathf.FloorToInt(currentDomainSize);
        }
    }

    private void UpdateSkeletonBoundaries()
    {
        SkeletonAI[] skeletons = FindObjectsOfType<SkeletonAI>();
        foreach (SkeletonAI skeleton in skeletons)
        {
            skeleton.boundaryX = currentDomainSize;
            skeleton.boundaryZ = currentDomainSize;
        }
        Debug.Log("Updated boundaries for " + skeletons.Length + " skeletons to: " + currentDomainSize);
    }

    private void UpdateEnemyBoundaries()
    {
        EnemyAI[] enemies = FindObjectsOfType<EnemyAI>();
        foreach (EnemyAI enemy in enemies)
        {
            enemy.boundaryX = currentDomainSize;
            enemy.boundaryZ = currentDomainSize;
        }
        Debug.Log("Updated boundaries for " + enemies.Length + " enemies to: " + currentDomainSize);
    }
}