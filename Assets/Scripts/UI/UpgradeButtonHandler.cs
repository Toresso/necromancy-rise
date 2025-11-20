using UnityEngine;

public class UpgradeButtonHandler : MonoBehaviour
{
    public void OnClickUpgradeAltar()
    {
        var res = DeathEnergySystem.Instance;
        if (!res)
        {
            Debug.LogError("[UpgradeButtonHandler] DeathEnergySystem.Instance not found");
            return;
        }

        bool ok = res.UpgradeAltar();
        if (!ok)
        {
            // тут можно показать тост «не хватает энергии»
            Debug.Log("[UpgradeButtonHandler] Not enough energy for altar upgrade");
        }
    }
}
