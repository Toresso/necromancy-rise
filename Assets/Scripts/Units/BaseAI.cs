using System;
using UnityEngine;
using UnityEngine.AI;

public class BaseAI : MonoBehaviour
{
    [Header("Config")]
    public UnitConfig config;

    [Header("Refs")]
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private Animator animator;

    [Serializable]
    public class RuntimeStats
    {
        public float moveSpeed;
        public float acceleration;
        public float angularSpeed;
        public float stoppingDistance;

        public float meleeRange;
        public float attackRate;   // уд/сек
        public float attackDamage;
        public float hitRadius;

        public float aggroRadius;
        public float repathInterval;
    }

    public RuntimeStats stats = new RuntimeStats();

    protected Transform target;
    protected bool isAlive = true;

    private float _attackCooldown;
    private float _repathTimer;

    private void OnEnable() => GameEvents.AiTick += OnAiTick;
    private void OnDisable() => GameEvents.AiTick -= OnAiTick;

    private void Awake()
    {
        if (!agent) agent = GetComponent<NavMeshAgent>();
        if (!animator) animator = GetComponentInChildren<Animator>();
        if (!agent) agent = gameObject.AddComponent<NavMeshAgent>();
    }

    private void Start()
    {
        if (!config)
        {
            Debug.LogError($"[{name}] BaseAI: UnitConfig not set");
            enabled = false;
            return;
        }

        stats.moveSpeed      = config.moveSpeed;
        stats.acceleration   = config.acceleration;
        stats.angularSpeed   = config.angularSpeed;
        stats.stoppingDistance = config.stoppingDistance;

        stats.meleeRange     = config.meleeRange;
        stats.attackRate     = Mathf.Max(0.01f, config.attackRate);
        stats.attackDamage   = config.attackDamage;
        stats.hitRadius      = Mathf.Max(0.05f, config.hitRadius);

        stats.aggroRadius    = config.aggroRadius;
        stats.repathInterval = Mathf.Max(0.05f, config.repathInterval);

        agent.speed = stats.moveSpeed;
        agent.acceleration = stats.acceleration;
        agent.angularSpeed = stats.angularSpeed;
        agent.stoppingDistance = stats.stoppingDistance;
        agent.updateRotation = true;
        agent.updatePosition = true;

        _attackCooldown = 0f;
        _repathTimer = 0f;
    }

    private void Update()
    {
        if (animator && agent)
        {
            float v = agent.velocity.magnitude;
            animator.SetFloat("MoveSpeed", v, 0.1f, Time.deltaTime);
        }
    }

    protected virtual void OnAiTick(float dt)
    {
        if (!isAlive) return;

        _repathTimer -= dt;
        if (target && _repathTimer <= 0f)
        {
            agent.SetDestination(target.position);
            _repathTimer = stats.repathInterval;
        }

        if (target && _attackCooldown <= 0f)
        {
            float dist = Vector3.Distance(transform.position, target.position);
            if (dist <= stats.meleeRange)
            {
                StartMeleeAttack();
            }
        }

        if (_attackCooldown > 0f) _attackCooldown -= dt;
    }

    protected virtual void StartMeleeAttack()
    {
        if (animator) animator.SetTrigger("Attack");
        float hitDelay = config.hitDelay;
        Invoke(nameof(ApplyMeleeHit), Mathf.Max(0f, hitDelay));
        _attackCooldown = 1f / stats.attackRate;
    }

    private void ApplyMeleeHit()
    {
        if (!target || !isAlive) return;

        Vector3 myPos = transform.position;
        Vector3 toTarget = target.position - myPos;
        toTarget.y = 0f;
        Vector3 dir = toTarget.sqrMagnitude > 0.0001f ? toTarget.normalized : transform.forward;
        Vector3 center = myPos + dir * Mathf.Max(0.1f, stats.meleeRange * 0.6f);

        Collider[] buf = Physics.OverlapSphere(center, stats.hitRadius, ~0, QueryTriggerInteraction.Ignore);
        Transform best = null;
        float bestDist = float.MaxValue;

        for (int i = 0; i < buf.Length; i++)
        {
            Transform t = buf[i].transform;
            if (t == target || t == target.root) { best = target; break; }
            float d = (t.position - target.position).sqrMagnitude;
            if (d < bestDist) { best = t; bestDist = d; }
        }

        Health h = (best ? best : target).GetComponent<Health>();
        if (h) h.ApplyDamage(stats.attackDamage, this);
    }

    protected void SetTarget(Transform t) => target = t;
}
