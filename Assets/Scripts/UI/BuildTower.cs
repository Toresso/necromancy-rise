using UnityEngine;
using UnityEngine.EventSystems;

public class BuildTower : MonoBehaviour
{
    [Header("Blueprint")]
    public GameObject towerPrefab;

    private void Start()
    {
        if (!BuildManager.Instance)
            Debug.LogError("[BuildTower] BuildManager.Instance not found on scene");
    }

    // вызывается кнопкой в UI
    public void OnBuildButtonClick()
    {
        if (!BuildManager.Instance || !towerPrefab) return;
        BuildManager.Instance.SelectBlueprint(towerPrefab);
    }

    private void Update()
    {
        if (!BuildManager.Instance || !BuildManager.Instance.IsBuildMode) return;

        // ЛКМ — ставим, если кликнули не по UI
        if (Input.GetMouseButtonDown(0) && !EventSystem.current.IsPointerOverGameObject())
        {
            if (TryGetPointOnGround(out var pos, out var rot))
            {
                if (BuildManager.Instance.TryPlaceAt(pos, rot))
                {
                    // остаемся в режиме билда или выходим — на твое усмотрение
                    // BuildManager.Instance.CancelBuildMode();
                }
            }
        }

        // ESC — выход из режима билда
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            BuildManager.Instance.CancelBuildMode();
        }
    }

    private bool TryGetPointOnGround(out Vector3 pos, out Quaternion rot)
    {
        Ray ray = Camera.main ? Camera.main.ScreenPointToRay(Input.mousePosition) : new Ray();
        if (Physics.Raycast(ray, out var hit, 500f, BuildManager.Instance.groundMask))
        {
            pos = hit.point;
            rot = Quaternion.identity;
            return true;
        }
        pos = default;
        rot = Quaternion.identity;
        return false;
    }
}
