using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private int maxHp = 20;
    private int hp;

    public bool IsAlive() => hp > 0;

    private void Awake()
    {
        hp = maxHp;
    }

    public void ApplyDamage(float damage, object source)
    {
        int d = Mathf.CeilToInt(Mathf.Max(0, damage));
        hp = Mathf.Max(0, hp - d);
        if (hp <= 0) Die();
    }

    private void Die()
    {
        // тут можно дернуть GameEvents.OnDeath и отписаться из UnitManager
        Destroy(gameObject);
    }
}
