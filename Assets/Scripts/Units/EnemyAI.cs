using UnityEngine;

public class EnemyAI : BaseAI
{
    public float attackRange = 2f;
    public float attackCooldown = 1f;
    public Transform altarTarget; // Ссылка на алтарь для движения
    public float energyReward = 10f; // Награда в энергии
    public float bonesReward = 5f; // Награда в костях

    private float lastAttackTime;
    private GameObject currentTarget;

    void Start()
    {
        StartBase();
        lastAttackTime = Time.time;
        Debug.Log("Enemy spawned at: " + transform.position + ", Health: " + currentHealth);
    }

    void Update()
    {
        currentTarget = FindNearestTarget();
        if (currentTarget != null)
        {
            Vector3 directionToTarget = (currentTarget.transform.position - transform.position).normalized;
            Move(directionToTarget); // Из BaseAI
            if (Vector3.Distance(transform.position, currentTarget.transform.position) <= attackRange && Time.time >= lastAttackTime + attackCooldown)
            {
                DamageTarget(currentTarget);
                lastAttackTime = Time.time;
            }
        }
        ClampToBoundaries(); // Из BaseAI
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Altar") && Time.time >= lastAttackTime + attackCooldown)
        {
            Altar altar = other.GetComponent<Altar>();
            if (altar != null)
            {
                altar.TakeDamage(damage); // damage из BaseAI
                lastAttackTime = Time.time;
                Debug.Log("Enemy dealt " + damage + " damage to altar!");
            }
        }
    }

    private GameObject FindNearestTarget()
    {
        GameObject nearest = null;
        float minDistance = Mathf.Infinity;

        SkeletonAI[] skeletons = FindObjectsOfType<SkeletonAI>();
        foreach (SkeletonAI skeleton in skeletons)
        {
            float distance = Vector3.Distance(transform.position, skeleton.transform.position);
            if (distance < minDistance)
            {
                minDistance = distance;
                nearest = skeleton.gameObject;
            }
        }

        TowerAI[] towers = FindObjectsOfType<TowerAI>();
        foreach (TowerAI tower in towers)
        {
            float distance = Vector3.Distance(transform.position, tower.transform.position);
            if (distance < minDistance)
            {
                minDistance = distance;
                nearest = tower.gameObject;
            }
        }

        Altar altar = FindObjectOfType<Altar>();
        if (altar != null)
        {
            float distance = Vector3.Distance(transform.position, altar.transform.position);
            if (distance < minDistance)
            {
                minDistance = distance;
                nearest = altar.gameObject;
            }
        }

        return nearest;
    }

    private void DamageTarget(GameObject target)
    {
        SkeletonAI skeleton = target.GetComponent<SkeletonAI>();
        if (skeleton != null)
        {
            skeleton.TakeDamage(damage);
            Debug.Log("Enemy dealt " + damage + " damage to skeleton at: " + target.transform.position);
            return;
        }
        TowerAI tower = target.GetComponent<TowerAI>();
        if (tower != null)
        {
            tower.TakeDamage(damage);
            Debug.Log("Enemy dealt " + damage + " damage to tower at: " + target.transform.position);
            return;
        }
        Altar altar = target.GetComponent<Altar>();
        if (altar != null)
        {
            altar.TakeDamage(damage);
            Debug.Log("Enemy dealt " + damage + " damage to altar!");
        }
    }
}