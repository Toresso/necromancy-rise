using UnityEngine;

public class OutingButtonHandler : MonoBehaviour
{
    public DeathEnergySystem deathEnergySystem; // Ссылка на систему энергии

    public void OnOutingButtonClicked()
    {
        if (deathEnergySystem != null)
        {
            deathEnergySystem.PerformOuting();
            Debug.Log("Outing button clicked!");
        }
        else
        {
            Debug.LogWarning("DeathEnergySystem не привязан!");
        }
    }
}