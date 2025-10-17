using UnityEngine;
using TMPro;

public class Altar : MonoBehaviour
{
    public GameObject darkSkeletonPrefab; // Префаб тёмного скелета
    public float darkSummonCost = 15f; // Стоимость призыва тёмного скелета
    public DeathEnergySystem deathEnergySystem; // Ссылка на систему энергии
    public GameObject skeletonPrefab; // Префаб скелета для призыва
    public float summonCost = 10f; // Стоимость призыва одного скелета
    public float maxHealth = 100f; // Максимальное здоровье алтаря
    public float currentHealth; // Текущее здоровье
    public TMP_Text healthText; // UI текст для здоровья

    void Start()
    {
        // Инициализация здоровья
        currentHealth = maxHealth;
        Debug.Log("Altar initialized with health: " + currentHealth);
        UpdateUI();
    }

    void Update()
    {
        // Проверка ввода Space для призыва (без Shift)
        if (Input.GetKeyDown(KeyCode.Space) && !Input.GetKey(KeyCode.LeftShift))
        {
            Debug.Log("Space pressed (no Shift)! Attempting to summon skeleton.");
            SummonSkeleton();
        }
    }

    public void SummonSkeleton()
    {
        // Проверка наличия системы
        if (deathEnergySystem == null)
        {
            Debug.LogWarning("DeathEnergySystem не привязан!");
            return;
        }
        // Проверка и трата энергии
        if (!deathEnergySystem.SpendEnergy(summonCost))
        {
            Debug.Log("Not enough energy to summon! Current: " + deathEnergySystem.currentEnergy);
            return;
        }
        // Проверка префаба
        if (skeletonPrefab == null)
        {
            Debug.LogWarning("Skeleton Prefab не привязан!");
        }
        else
        {
            Vector3 spawnPosition = transform.position + new Vector3(1f, 0f, -1f);
            GameObject skeleton = Instantiate(skeletonPrefab, spawnPosition, Quaternion.identity);
            SkeletonAI skeletonAI = skeleton.GetComponent<SkeletonAI>();
            if (skeletonAI != null)
            {
                DomainManager domainManager = FindObjectOfType<DomainManager>();
                if (domainManager != null)
                {
                    skeletonAI.boundaryX = domainManager.currentDomainSize;
                    skeletonAI.boundaryZ = domainManager.currentDomainSize;
                    Debug.Log("New skeleton boundaries set to: " + domainManager.currentDomainSize);
                }
            }
            Debug.Log("Skeleton summoned at: " + spawnPosition);
        }

        // Активация эффекта призыва
        ParticleSystem summonEffect = GetComponent<ParticleSystem>();
        if (summonEffect != null)
        {
            summonEffect.Play();
            Debug.Log("Summon effect played.");
        }
        else
        {
            Debug.LogWarning("ParticleSystem не найден на Altar!");
        }
    }

    public void SummonDarkSkeleton()
    {
        // Проверка и трата энергии
        if (deathEnergySystem.bones >= 5f && deathEnergySystem.SpendEnergy(darkSummonCost))
        {
            deathEnergySystem.bones -= 5f;
            deathEnergySystem.UpdateUI();
            // Призыв тёмного скелета
            Vector3 spawnPosition = transform.position + new Vector3(1f, 0f, -1f);
            GameObject darkSkeleton = Instantiate(darkSkeletonPrefab, spawnPosition, Quaternion.identity);
            SkeletonAI skeletonAI = darkSkeleton.GetComponent<SkeletonAI>();
            if (skeletonAI != null)
            {
                DomainManager domainManager = FindObjectOfType<DomainManager>();
                if (domainManager != null)
                {
                    skeletonAI.boundaryX = domainManager.currentDomainSize;
                    skeletonAI.boundaryZ = domainManager.currentDomainSize;
                    Debug.Log("New dark skeleton boundaries set to: " + domainManager.currentDomainSize);
                }
            }
            Debug.Log("Dark Skeleton summoned at: " + spawnPosition);
        }
        else
        {
            Debug.Log("Not enough bones or energy for dark skeleton!");
            return;
        }

        // Активация эффекта призыва
        ParticleSystem summonEffect = GetComponent<ParticleSystem>();
        if (summonEffect != null)
        {
            summonEffect.Play();
            Debug.Log("Summon effect played.");
        }
        else
        {
            Debug.LogWarning("ParticleSystem не найден на Altar!");
        }
    }

    public void TakeDamage(float damage)
    {
        // Получение урона
        currentHealth = Mathf.Max(0f, currentHealth - damage);
        Debug.Log("Altar took damage: " + damage + ", Current health: " + currentHealth);
        if (currentHealth <= 0)
        {
            Debug.Log("Altar destroyed!");
            // Пока без game over, задел для будущего
        }
        if (currentHealth <= 0)
        {
            Debug.Log("Altar destroyed!");
            // Game Over
            Time.timeScale = 0f; // Заморозка игры
            GameObject.Find("UICanvas").AddComponent<GameOverUI>(); // Задел для UI
        }
        UpdateUI();
    }

    private void UpdateUI()
    {
        if (healthText != null)
        {
            healthText.text = "Altar Health: " + Mathf.FloorToInt(currentHealth).ToString();
        }
    }
}