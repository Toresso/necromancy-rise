using UnityEngine;

public class OutingButtonHandler : MonoBehaviour
{
    public void OnClickOuting()
    {
        if (!RaidSystem.Instance)
        {
            Debug.LogError("[OutingButtonHandler] RaidSystem.Instance not found");
            return;
        }
        RaidSystem.Instance.StartRaid();
    }
}
