using UnityEngine;

public class SkeletonAI : BaseAI
{
    public float lifeTime = 20f; // Время жизни (0 = вечный)
    public float enemyDetectionRadius = 5f; // Радиус обнаружения
    public float attackCooldown = 1f; // Таймер атаки

    private Vector3 randomDirection;
    private float nextDirectionChangeTime;
    private float lastAttackTime;

    void Start()
    {
        StartBase(); // Инициализация HP, урона из BaseAI
        lastAttackTime = Time.time;
        if (lifeTime > 0f)
        {
            Destroy(gameObject, lifeTime);
        }
        ChangeDirection();
        Debug.Log("Skeleton spawned at: " + transform.position + ", Health: " + currentHealth + (lifeTime > 0f ? ", LifeTime: " + lifeTime : ", Eternal"));
    }

    void Update()
    {
        // Поиск врага
        GameObject nearestEnemy = FindNearestEnemy();
        if (nearestEnemy != null)
        {
            Vector3 directionToEnemy = (nearestEnemy.transform.position - transform.position).normalized;
            Move(directionToEnemy); // Из BaseAI
            Debug.Log("Skeleton moving to enemy at: " + nearestEnemy.transform.position);
        }
        else
        {
            if (Time.time >= nextDirectionChangeTime)
            {
                ChangeDirection();
            }
            Move(randomDirection); // Из BaseAI
        }
        ClampToBoundaries(); // Из BaseAI
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Enemy") && Time.time >= lastAttackTime + attackCooldown)
        {
            EnemyAI enemy = other.GetComponent<EnemyAI>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage); // damage из BaseAI
                lastAttackTime = Time.time;
                Debug.Log("Skeleton dealt " + damage + " damage to enemy at: " + other.transform.position);
            }
        }
    }

    private GameObject FindNearestEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        GameObject nearestEnemy = null;
        float minDistance = enemyDetectionRadius;

        foreach (GameObject enemy in enemies)
        {
            float distance = Vector3.Distance(transform.position, enemy.transform.position);
            if (distance < minDistance)
            {
                minDistance = distance;
                nearestEnemy = enemy;
            }
        }
        return nearestEnemy;
    }

    private void ChangeDirection()
    {
        randomDirection = new Vector3(Random.Range(-1f, 1f), 0f, Random.Range(-1f, 1f)).normalized;
        nextDirectionChangeTime = Time.time + Random.Range(1f, 3f);
        Debug.Log("Skeleton changed direction to: " + randomDirection);
    }
}