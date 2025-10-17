using UnityEngine;
using TMPro;

public class DeathEnergySystem : MonoBehaviour
{
    //Параметры энергии
    public float generationRate = 2f; // Базовая скорость генерации (единиц/сек)
    public float generationMultiplier = 1f; // Множитель от апгрейдов
    //Параметры апгрейда алтаря
    public float upgradeCost = 50f; // Стоимость апгрейда
    public float generationIncrease = 0.5f; // Увеличение генерации за апгрейд
    public float summonCostReduction = 1f; // Уменьшение стоимости призыва
    private int upgradeLevel = 0; // Уровень апгрейда
    //Параметры вылазок
    public float outingCost = 30f; // Стоимость вылазки
    public float rareResourcesGain = 5f; // Получение ресурсов за вылазку
    //Ресурсы
    public float currentEnergy = 10f; // Начальная энергия
    public float rareResources = 0f; // Редкие ресурсы
    public float bones = 0f; // кости

    public TMP_Text energyText; // UI текст для энергии
    public TMP_Text rareResourcesText; // UI текст для ресурсов
    public TMP_Text bonesText; // UI текст для костей

    public bool PerformOuting()
    {
        if (currentEnergy >= outingCost)
        {
            currentEnergy -= outingCost;
            // Трата тёмного скелета
            SkeletonAI[] skeletons = FindObjectsOfType<SkeletonAI>();
            SkeletonAI darkSkeleton = null;
            foreach (SkeletonAI skeleton in skeletons)
            {
                if (skeleton.maxHealth == 20f) // Тёмный скелет
                {
                    darkSkeleton = skeleton;
                    break;
                }
            }
            if (darkSkeleton != null)
            {
                Destroy(darkSkeleton.gameObject);
                Debug.Log("Dark Skeleton sent on outing and lost.");
            }
            else
            {
                Debug.Log("No dark skeletons available for outing!");
                return false;
            }
            // Шанс успеха
            if (Random.Range(0f, 1f) <= 0.7f)
            {
                ApplyArtifactBuff();
                rareResources+=10;
                Debug.Log("Outing successful! Artifact gained.");
            }
            else
            {
                Debug.Log("Outing failed! No artifact.");
            }
            EnemySpawner spawner = FindObjectOfType<EnemySpawner>();
            if (spawner != null)
            {
                spawner.IncreaseIrritation();
            }
            UpdateUI();
            return true;
        }
        Debug.Log("Not enough energy for outing! Current: " + currentEnergy);
        return false;
    }

    private void ApplyArtifactBuff()
    {
        // Постоянный бафф: +1 к generationRate
        generationRate += 1f;
        Debug.Log("Artifact buff applied! New generation rate: " + generationRate);
    }


    void Update()
    {
        // Накопление энергии с учётом апгрейдов
        currentEnergy += (generationRate * generationMultiplier) * Time.deltaTime;
        UpdateUI();
    }

    public bool SpendEnergy(float amount)
    {
        // Проверка и трата энергии
        if (currentEnergy >= amount)
        {
            currentEnergy -= amount;
            UpdateUI();
            return true;
        }
        Debug.Log("Not enough energy! Current: " + currentEnergy);
        return false;
    }

    public bool UpgradeAltar()
    {
        // Проверка и выполнение апгрейда
        if (currentEnergy >= upgradeCost)
        {
            currentEnergy -= upgradeCost;
            upgradeLevel++;
            generationMultiplier += generationIncrease / generationRate; // Увеличиваем множитель
            Altar altar = FindObjectOfType<Altar>();
            if (altar != null)
            {
                altar.summonCost = Mathf.Max(1f, altar.summonCost - summonCostReduction);
                Debug.Log("Altar upgraded! Level: " + upgradeLevel + ", Generation: " + (generationRate * generationMultiplier) + ", Summon Cost: " + altar.summonCost);
            }
            UpdateUI();
            return true;
        }
        Debug.Log("Not enough energy for upgrade! Current: " + currentEnergy);
        return false;
    }

    public void UpdateUI()
    {
        if (energyText != null)
        {
            energyText.text = "Death Energy: " + Mathf.FloorToInt(currentEnergy).ToString();
        }
        if (rareResourcesText != null)
        {
            rareResourcesText.text = "Rare Resources: " + Mathf.FloorToInt(rareResources).ToString();
        }
        if (bonesText != null)
        {
            bonesText.text = "Bones: " + Mathf.FloorToInt(bones).ToString();
        }
    }


    public void TestMethod()
    {
        currentEnergy = currentEnergy + 10f;
        UpdateUI();
    }
}