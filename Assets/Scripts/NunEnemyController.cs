using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(Animator))]
public class NunEnemyController : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public Transform eyePoint;

    [Header("Patrol")]
    public Transform[] patrolPoints;
    public float waitAtPointTime = 2f;

    [Header("Vision")]
    public float viewDistance = 12f;
    public float viewAngle = 90f;

    [Header("Movement")]
    public float patrolSpeed = 1.2f;
    public float chaseSpeed = 2.6f;
    public float turnSpeed = 6f;

    [Header("Attack")]
    public float attackRange = 1.7f;
    public float damage = 20f;
    public float attackCooldown = 2f;
    public float alertHoldTime = 1.2f;

    private NavMeshAgent agent;
    private Animator animator;
    private int patrolIndex;
    private float waitTimer;
    private float lastAttackTime = -999f;
    private float lastSeenPlayerTime = -999f;

    private enum NunState
    {
        Patrol,
        Chase,
        Attack
    }

    private NunState state = NunState.Patrol;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
    }

    void Start()
    {
        agent.speed = patrolSpeed;

        if (patrolPoints != null && patrolPoints.Length > 0)
            agent.SetDestination(patrolPoints[patrolIndex].position);
    }

    void Update()
    {
        if (player == null)
        {
            UpdateAnimator();
            return;
        }

        bool canSeePlayer = CanSeePlayer();
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        if (canSeePlayer)
            lastSeenPlayerTime = Time.time;

        switch (state)
        {
            case NunState.Patrol:
                UpdatePatrol(canSeePlayer);
                if (canSeePlayer)
                    BeginChase();
                break;

            case NunState.Chase:
                UpdateChase(canSeePlayer, distanceToPlayer);
                break;

            case NunState.Attack:
                UpdateAttack(distanceToPlayer, canSeePlayer);
                break;
        }

        UpdateAnimator();
    }

    void UpdatePatrol(bool canSeePlayer)
    {
        agent.speed = patrolSpeed;

        if (patrolPoints == null || patrolPoints.Length == 0)
        {
            agent.ResetPath();
            return;
        }

        if (!agent.pathPending && agent.remainingDistance <= 0.3f)
        {
            waitTimer += Time.deltaTime;

            if (waitTimer >= waitAtPointTime)
            {
                patrolIndex = (patrolIndex + 1) % patrolPoints.Length;
                agent.SetDestination(patrolPoints[patrolIndex].position);
                waitTimer = 0f;
            }
        }

        if (canSeePlayer)
            FaceTarget(player.position);
    }

    void BeginChase()
    {
        state = NunState.Chase;
        agent.speed = chaseSpeed;
        animator.SetBool("Alert", true);
    }

    void UpdateChase(bool canSeePlayer, float distanceToPlayer)
    {
        agent.speed = chaseSpeed;
        agent.isStopped = false;
        agent.SetDestination(player.position);
        FaceTarget(player.position);

        if (distanceToPlayer <= attackRange)
        {
            state = NunState.Attack;
            agent.isStopped = true;
            return;
        }

        if (!canSeePlayer && Time.time - lastSeenPlayerTime > alertHoldTime)
        {
            state = NunState.Patrol;
            animator.SetBool("Alert", false);
            agent.isStopped = false;

            if (patrolPoints != null && patrolPoints.Length > 0)
                agent.SetDestination(patrolPoints[patrolIndex].position);
        }
    }

    void UpdateAttack(float distanceToPlayer, bool canSeePlayer)
    {
        agent.isStopped = true;
        FaceTarget(player.position);

        if (distanceToPlayer > attackRange + 0.35f)
        {
            state = NunState.Chase;
            agent.isStopped = false;
            return;
        }

        if (Time.time >= lastAttackTime + attackCooldown)
        {
            animator.SetTrigger("Attack");

            PlayerHealth health = player.GetComponent<PlayerHealth>();
            if (health != null)
                health.TakeDamage(damage);

            lastAttackTime = Time.time;
        }

        if (!canSeePlayer && Time.time - lastSeenPlayerTime > alertHoldTime)
        {
            state = NunState.Patrol;
            animator.SetBool("Alert", false);
            agent.isStopped = false;
        }
    }

    void UpdateAnimator()
    {
        Vector3 horizontalVelocity = agent.velocity;
        horizontalVelocity.y = 0f;

        float normalizedSpeed = horizontalVelocity.magnitude / Mathf.Max(chaseSpeed, 0.01f);
        animator.SetFloat("Speed", normalizedSpeed);
    }

    void FaceTarget(Vector3 targetPosition)
    {
        Vector3 direction = targetPosition - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude <= 0.001f)
            return;

        Quaternion targetRotation = Quaternion.LookRotation(direction.normalized);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * turnSpeed);
    }

    bool CanSeePlayer()
    {
        Transform source = eyePoint != null ? eyePoint : transform;
        Vector3 toPlayer = player.position - source.position;
        float distance = toPlayer.magnitude;

        if (distance > viewDistance)
            return false;

        float angle = Vector3.Angle(transform.forward, toPlayer);
        if (angle > viewAngle * 0.5f)
            return false;

        if (Physics.Raycast(source.position, toPlayer.normalized, out RaycastHit hit, viewDistance))
            return hit.transform == player;

        return false;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);

        Transform source = eyePoint != null ? eyePoint : transform;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(source.position, viewDistance);
    }
}
