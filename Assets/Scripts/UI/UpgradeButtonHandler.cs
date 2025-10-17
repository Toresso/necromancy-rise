using UnityEngine;

public class UpgradeButtonHandler : MonoBehaviour
{
    public DeathEnergySystem deathEnergySystem; // Ссылка на систему энергии

    public void OnUpgradeButtonClicked()
    {
        if (deathEnergySystem != null)
        {
            deathEnergySystem.UpgradeAltar();
            Debug.Log("Upgrade button clicked!");
        }
        else
        {
            Debug.LogWarning("DeathEnergySystem не привязан к UpgradeButtonHandler!");
        }
    }
}