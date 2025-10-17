using UnityEngine;

public class TowerAI : BaseAI
{
    public float attackRange = 5f;
    public float attackCooldown = 2f;
    public ParticleSystem attackEffect;
    private float lastAttackTime;


    void Start()
    {
        StartBase(); // Инициализация HP
        lastAttackTime = Time.time;
        Debug.Log("Tower initialized at: " + transform.position + ", Health: " + currentHealth);
    }

    void Update()
    {
        GameObject nearestEnemy = FindNearestEnemy();
        if (nearestEnemy != null && Time.time >= lastAttackTime + attackCooldown)
        {
            EnemyAI enemyAI = nearestEnemy.GetComponent<EnemyAI>();
            if (enemyAI != null)
            {
                enemyAI.TakeDamage(damage);
                lastAttackTime = Time.time;
                Debug.Log("Tower dealt " + damage + " damage to enemy at: " + nearestEnemy.transform.position);
                if (attackEffect != null)
                {
                    attackEffect.Play();
                }
            }
        }
    }

    public override void TakeDamage(float damage)
    {
        currentHealth = Mathf.Max(0f, currentHealth - damage);
        Debug.Log("Tower took damage: " + damage + ", Current health: " + currentHealth);
        if (currentHealth <= 0)
        {
            Debug.Log("Tower destroyed at: " + transform.position);
            Destroy(gameObject);
        }
    }

    private GameObject FindNearestEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        GameObject nearest = null;
        float minDistance = attackRange;

        foreach (GameObject enemy in enemies)
        {
            float distance = Vector3.Distance(transform.position, enemy.transform.position);
            if (distance < minDistance)
            {
                minDistance = distance;
                nearest = enemy;
            }
        }
        return nearest;
    }
}