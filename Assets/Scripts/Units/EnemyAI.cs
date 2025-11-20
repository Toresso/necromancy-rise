using UnityEngine;

public class EnemyAI : BaseAI
{
    protected override void OnAiTick(float dt)
    {
        base.OnAiTick(dt);

        if (!target)
        {
            var t = UnitManager.Instance ?
                UnitManager.Instance.GetNearestAlly(transform.position) : null;
            if (t) SetTarget(t.transform);
        }
        else
        {
            var h = target.GetComponent<Health>();
            if (!h || !h.IsAlive()) SetTarget(null);
        }
    }
}
