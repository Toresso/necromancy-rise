using UnityEngine;

public class ExpandDomainButtonHandler : MonoBehaviour
{
    public DomainManager domainManager; // Ссылка на домен

    public void OnExpandDomainClicked()
    {
        if (domainManager != null)
        {
            domainManager.ExpandDomain();
            Debug.Log("Expand Domain button clicked!");
        }
        else
        {
            Debug.LogWarning("DomainManager не привязан!");
        }
    }
}