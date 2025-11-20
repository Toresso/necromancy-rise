using UnityEngine;

public class ExpandDomainButtonHandler : MonoBehaviour
{
    public void OnClickExpand()
    {
        if (!DomainManager.Instance)
        {
            Debug.LogError("[ExpandDomainButtonHandler] DomainManager.Instance not found");
            return;
        }
        DomainManager.Instance.ExpandDomain();
    }
}
