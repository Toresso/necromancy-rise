using UnityEngine;

public class SkeletonAI : BaseAI
{
    protected override void OnAiTick(float dt)
    {
        base.OnAiTick(dt);

        if (!target)
        {
            var t = UnitManager.Instance ?
                UnitManager.Instance.GetNearestEnemy(transform.position) : null;
            if (t) SetTarget(t.transform);
        }
        else
        {
            var h = target.GetComponent<Health>();
            if (!h || !h.IsAlive()) SetTarget(null);
        }
    }
}
