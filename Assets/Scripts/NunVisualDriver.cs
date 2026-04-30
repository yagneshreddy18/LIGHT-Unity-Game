using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(Animator))]
public class NunVisualDriver : MonoBehaviour
{
    [Header("Sources")]
    public EnemyAI enemyAI;
    public NavMeshAgent agentOverride;

    [Header("Animation")]
    public string speedParam = "Speed";
    public string alertParam = "Alert";
    public string attackParam = "Attack";
    public float speedDamp = 8f;
    public float walkThreshold = 0.08f;
    public float runThreshold = 0.6f;

    [Header("Turning")]
    public bool rotateVisualTowardMovement = true;
    public float modelForwardOffsetY = -90f;
    public float turnSmooth = 10f;
    public float turnMoveThreshold = 0.05f;

    [Header("Visibility")]
    public bool createRevealLight = true;
    public Color revealColor = new Color(0.82f, 0.87f, 1f, 1f);
    public float idleRevealIntensity = 0.2f;
    public float chaseRevealIntensity = 1.1f;
    public float revealRange = 5f;
    public float revealLightHeight = 1.6f;
    public float revealSmooth = 6f;
    public float revealForwardOffset = 0.12f;

    private Animator animator;
    private NavMeshAgent agent;
    private Light revealLight;
    private float currentSpeed;
    private float lastAttackObserved = -999f;
    private Vector3 lastSourcePosition;

    void Awake()
    {
        animator = GetComponent<Animator>();
        agent = agentOverride;

        if (enemyAI == null)
            enemyAI = GetComponentInParent<EnemyAI>();

        if (agent == null && enemyAI != null)
            agent = enemyAI.Agent;

        if (createRevealLight)
            EnsureRevealLight();

        Transform movementSource = enemyAI != null ? enemyAI.transform : transform;
        lastSourcePosition = movementSource.position;
    }

    void LateUpdate()
    {
        if (animator == null)
            return;

        float normalizedSpeed = GetNormalizedSpeed();
        currentSpeed = Mathf.Lerp(currentSpeed, normalizedSpeed, Time.deltaTime * speedDamp);
        animator.SetFloat(speedParam, currentSpeed);

        bool isAlert = enemyAI != null && enemyAI.CurrentState != EnemyAI.EnemyState.Patrol;
        animator.SetBool(alertParam, isAlert);

        if (enemyAI != null && enemyAI.LastSuccessfulAttackTime > lastAttackObserved)
        {
            lastAttackObserved = enemyAI.LastSuccessfulAttackTime;
            animator.SetTrigger(attackParam);
        }

        UpdateVisualRotation();
        UpdateRevealLight(isAlert, currentSpeed);
    }

    float GetNormalizedSpeed()
    {
        Transform movementSource = enemyAI != null ? enemyAI.transform : transform;
        float maxSpeed = agent != null ? Mathf.Max(agent.speed, 0.01f) : 1f;

        Vector3 sourceDelta = movementSource.position - lastSourcePosition;
        sourceDelta.y = 0f;
        lastSourcePosition = movementSource.position;

        float deltaSpeed = sourceDelta.magnitude / Mathf.Max(Time.deltaTime, 0.0001f);
        float normalized = 0f;

        if (agent != null)
        {
            Vector3 horizontalVelocity = agent.velocity;
            horizontalVelocity.y = 0f;
            normalized = Mathf.Clamp01(horizontalVelocity.magnitude / maxSpeed);

            // Some NavMeshAgent setups report near-zero velocity during path updates,
            // so fall back to desired velocity if the enemy is clearly moving.
            if (normalized < walkThreshold)
            {
                Vector3 desiredVelocity = agent.desiredVelocity;
                desiredVelocity.y = 0f;
                normalized = Mathf.Clamp01(desiredVelocity.magnitude / maxSpeed);
            }
        }

        if (normalized < walkThreshold)
            normalized = Mathf.Clamp01(deltaSpeed / maxSpeed);

        if (normalized < walkThreshold)
            return 0f;

        if (normalized > runThreshold)
            return 1f;

        return Mathf.InverseLerp(walkThreshold, runThreshold, normalized);
    }

    void EnsureRevealLight()
    {
        revealLight = GetComponentInChildren<Light>(true);
        if (revealLight != null)
            return;

        GameObject lightObject = new GameObject("NunRevealLight");
        lightObject.transform.SetParent(transform, false);
        lightObject.transform.localPosition = GetRevealLocalPosition();

        revealLight = lightObject.AddComponent<Light>();
        revealLight.type = LightType.Point;
        revealLight.color = revealColor;
        revealLight.range = revealRange;
        revealLight.intensity = idleRevealIntensity;
        revealLight.shadows = LightShadows.None;
        revealLight.renderMode = LightRenderMode.Auto;
    }

    void UpdateVisualRotation()
    {
        if (!rotateVisualTowardMovement || agent == null)
            return;

        Vector3 origin = enemyAI != null ? enemyAI.transform.position : transform.position;
        Vector3 facingDirection = agent.steeringTarget - origin;
        facingDirection.y = 0f;

        if (facingDirection.sqrMagnitude < turnMoveThreshold * turnMoveThreshold)
        {
            facingDirection = agent.desiredVelocity;
            facingDirection.y = 0f;
        }

        if (facingDirection.sqrMagnitude < turnMoveThreshold * turnMoveThreshold)
        {
            facingDirection = agent.velocity;
            facingDirection.y = 0f;
        }

        if (enemyAI != null && enemyAI.CurrentState == EnemyAI.EnemyState.Attack && enemyAI.PlayerTarget != null)
        {
            facingDirection = enemyAI.PlayerTarget.position - transform.position;
            facingDirection.y = 0f;
        }

        if (facingDirection.sqrMagnitude < 0.001f)
            return;

        Quaternion worldTargetRotation = Quaternion.LookRotation(facingDirection.normalized, Vector3.up);
        Quaternion modelOffset = Quaternion.Euler(0f, modelForwardOffsetY, 0f);

        if (transform.parent != null)
        {
            Quaternion targetLocalRotation = Quaternion.Inverse(transform.parent.rotation) * worldTargetRotation * modelOffset;
            transform.localRotation = Quaternion.Slerp(transform.localRotation, targetLocalRotation, Time.deltaTime * turnSmooth);
            return;
        }

        Quaternion targetRotation = worldTargetRotation * modelOffset;
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * turnSmooth);
    }

    void UpdateRevealLight(bool isAlert, float normalizedSpeed)
    {
        if (revealLight == null)
            return;

        float targetIntensity = idleRevealIntensity;

        if (isAlert)
            targetIntensity = chaseRevealIntensity;
        else if (normalizedSpeed > 0.05f)
            targetIntensity = Mathf.Lerp(idleRevealIntensity, chaseRevealIntensity * 0.6f, normalizedSpeed);

        revealLight.intensity = Mathf.Lerp(revealLight.intensity, targetIntensity, Time.deltaTime * revealSmooth);
        revealLight.range = revealRange;
        revealLight.transform.localPosition = GetRevealLocalPosition();
    }

    Vector3 GetRevealLocalPosition()
    {
        if (enemyAI != null && enemyAI.eyePoint != null)
        {
            Vector3 localEyePosition = transform.InverseTransformPoint(enemyAI.eyePoint.position);
            return localEyePosition + new Vector3(0f, 0f, revealForwardOffset);
        }

        return new Vector3(0f, revealLightHeight, revealForwardOffset);
    }
}
