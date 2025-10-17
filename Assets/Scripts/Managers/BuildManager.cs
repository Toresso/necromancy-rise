using UnityEngine;

public class BuildManager : MonoBehaviour
{
    public DeathEnergySystem deathEnergySystem; // Ссылка на систему энергии
    public DomainManager domainManager; // Ссылка на домен для границ
    public Camera mainCamera; // Ссылка на камеру
    public LayerMask groundLayer; // Layer для пола (Plane)

    private GameObject buildingPrefab; // Текущий префаб для постройки
    private float buildCostEnergy; // Стоимость в энергии
    private float buildCostBones; // Стоимость в костях
    private bool isBuildingMode = false; // Режим постройки (активируется кнопкой)

    void Start()
    {
        // Инициализация
        mainCamera = Camera.main; // Автоматически находим камеру
        Debug.Log("BuildManager initialized.");
    }

    void Update()
    {
        if (isBuildingMode && Input.GetMouseButtonDown(0)) // Левый клик для постройки
        {
            Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, groundLayer))
            {
                Vector3 buildPosition = hit.point;
                buildPosition.y = 0.5f; // Высота над полом

                // Проверка границ домена
                if (Mathf.Abs(buildPosition.x) < domainManager.currentDomainSize && Mathf.Abs(buildPosition.z) < domainManager.currentDomainSize)
                {
                    if (deathEnergySystem.currentEnergy >= buildCostEnergy && deathEnergySystem.bones >= buildCostBones)
                    {
                        deathEnergySystem.currentEnergy -= buildCostEnergy;
                        deathEnergySystem.bones -= buildCostBones;
                        deathEnergySystem.UpdateUI();
                        Instantiate(buildingPrefab, buildPosition, Quaternion.identity);
                        Debug.Log("Building placed at: " + buildPosition);
                        isBuildingMode = false; // Выход из режима постройки
                    }
                    else
                    {
                        Debug.Log("Not enough resources to build!");
                    }
                }
                else
                {
                    Debug.Log("Cannot build outside domain boundaries!");
                }
            }
        }
    }

    public void StartBuilding(GameObject prefab, float costEnergy, float costBones)
    {
        // Активация режима постройки
        buildingPrefab = prefab;
        buildCostEnergy = costEnergy;
        buildCostBones = costBones;
        isBuildingMode = true;
        Debug.Log("Building mode activated for " + prefab.name);
    }
}