using UnityEngine;

public class BuildTowerButtonHandler : MonoBehaviour
{
    public DeathEnergySystem deathEnergySystem; // Ссылка на систему энергии
    public GameObject towerPrefab; // Префаб башни
    public float buildCostEnergy = 20f; // Стоимость в энергии
    public float buildCostBones = 10f; // Стоимость в костях

    public void OnBuildTowerClicked()
    {
        BuildManager buildManager = FindObjectOfType<BuildManager>();
        if (buildManager != null)
        {
            buildManager.StartBuilding(towerPrefab, buildCostEnergy, buildCostBones);
            Debug.Log("Started building mode for tower.");
        }
    }
}