using UnityEngine;
using UnityEngine.AI;

public class EnemyPatrol : MonoBehaviour
{
    public Transform[] patrolPoints;

    public Transform player;
    public EnemyVision vision;

    private NavMeshAgent agent;
    private int currentPoint = 0;

    // 🔥 Balanced memory
    private float lastSeenTime;
    public float memoryTime = 4f;

    // 🔥 Detection delay
    private float detectTimer = 0f;
    public float detectionDelay = 0.2f;

    // 🔥 Last known position
    private Vector3 lastKnownPosition;

    // 🔥 Cooldown
    private float chaseCooldown = 0.3f;
    private float lastChaseEndTime;

    private bool isChasing = false;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        if (patrolPoints.Length > 0)
        {
            agent.destination = patrolPoints[currentPoint].position;
        }
    }

    void Update()
    {
        // 🟣 COOLDOWN
        if (Time.time - lastChaseEndTime < chaseCooldown)
        {
            Patrol();
            return;
        }

        // 🔴 DETECTION
        if (vision != null && vision.canSeePlayer)
        {
            detectTimer += Time.deltaTime;

            if (detectTimer >= detectionDelay)
            {
                isChasing = true;
                lastSeenTime = Time.time;
                lastKnownPosition = player.position;

                agent.destination = lastKnownPosition;
                return;
            }
        }
        else
        {
            detectTimer = 0f;
        }

        // 🟡 MEMORY CHASE
        if (isChasing && Time.time - lastSeenTime < memoryTime)
        {
            agent.destination = lastKnownPosition;
            return;
        }

        // 🔵 END CHASE
        if (isChasing)
        {
            isChasing = false;
            lastChaseEndTime = Time.time;
        }

        // 🟢 PATROL
        Patrol();
    }

    void Patrol()
    {
        if (!agent.pathPending && agent.remainingDistance < 0.5f)
        {
            if (patrolPoints.Length == 0) return;

            currentPoint = (currentPoint + 1) % patrolPoints.Length;
            agent.destination = patrolPoints[currentPoint].position;
        }
    }
}