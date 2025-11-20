using UnityEngine;
using UnityEngine.AI;

public class BuildManager : MonoBehaviour
{
    public static BuildManager Instance;

    [Header("Placement")]
    public LayerMask groundMask = ~0;
    public float navmeshProbe = 2f;

    [Header("State")]
    [SerializeField] private GameObject selectedBlueprint;
    public bool IsBuildMode => selectedBlueprint != null;

    private void Awake()
    {
        if (Instance && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    public void SelectBlueprint(GameObject prefab)
    {
        selectedBlueprint = prefab;
    }

    public void CancelBuildMode()
    {
        selectedBlueprint = null;
    }

    public bool TryPlaceAt(Vector3 worldPos, Quaternion rotation)
    {
        if (!selectedBlueprint) return false;

        if (NavMesh.SamplePosition(worldPos, out var hit, navmeshProbe, NavMesh.AllAreas))
        {
            Instantiate(selectedBlueprint, hit.position, rotation);
            return true;
        }
        return false;
    }
}
