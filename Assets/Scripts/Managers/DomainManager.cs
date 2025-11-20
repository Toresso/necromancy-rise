using UnityEngine;

public class DomainManager : MonoBehaviour
{
    public static DomainManager Instance;

    [Header("Domain")]
    public Vector2 domainCenterXZ = Vector2.zero;
    public Vector2 domainHalfExtentsXZ = new Vector2(25, 25);

    [Header("Expand Settings")]
    public float expandStep = 2f;

    private void Awake()
    {
        if (Instance && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    public void UpdateUnitBoundaries()
    {
        // Сохранен для обратной совместимости вызовов, но логика в AI больше не использует boundary.
    }

    public void ExpandDomain()
    {
        domainHalfExtentsXZ.x += expandStep;
        domainHalfExtentsXZ.y += expandStep;
        // TODO: визуальное обновление/ивент, если нужно
        // GameEvents.DomainBoundsChanged?.Invoke(domainCenterXZ, domainHalfExtentsXZ);
    }

    public Vector3 GetPointOnPerimeter(float angleDeg, float y)
    {
        float rx = Mathf.Max(0.1f, domainHalfExtentsXZ.x);
        float rz = Mathf.Max(0.1f, domainHalfExtentsXZ.y);
        float rad = angleDeg * Mathf.Deg2Rad;

        float sx = Mathf.Cos(rad);
        float sz = Mathf.Sin(rad);
        float ax = Mathf.Abs(sx);
        float az = Mathf.Abs(sz);

        float scale = (ax / rx > az / rz) ? (rx / ax) : (rz / az);
        float px = domainCenterXZ.x + sx * scale;
        float pz = domainCenterXZ.y + sz * scale;

        return new Vector3(px, y, pz);
    }
}
