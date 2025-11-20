using UnityEngine;

public class TowerAI : MonoBehaviour
{
    public float range = 8f;
    public float shotsPerSecond = 1.0f;
    public float damagePerShot = 6f;
    private float cd;

    private void OnEnable() => GameEvents.AiTick += OnAiTick;
    private void OnDisable() => GameEvents.AiTick -= OnAiTick;

    private void OnAiTick(float dt)
    {
        cd -= dt;
        if (cd > 0) return;

        var target = UnitManager.Instance ?
            UnitManager.Instance.GetNearestEnemyInRange(transform.position, range) : null;
        if (!target) return;

        var h = target.GetComponent<Health>();
        if (h) h.ApplyDamage(damagePerShot, this);

        cd = 1f / Mathf.Max(0.01f, shotsPerSecond);
    }
}
