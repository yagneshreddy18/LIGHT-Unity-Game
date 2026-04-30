using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    public enum EnemyState
    {
        Patrol,
        Chase,
        Attack
    }

    [Header("References")]
    public Transform player;
    public Transform eyePoint;

    [Header("Audio")]
    public AudioSource spottedAudio;

    [Header("Patrol")]
    public Transform[] patrolPoints;
    public float waitTime = 2f;

    [Header("Vision")]
    public float viewDistance = 3.5f;
    public float viewAngle = 75f;

    [Header("Movement")]
    public float patrolSpeed = 1.5f;
    public float chaseSpeed = 2f;

    [Header("Attack")]
    public float attackRange = 1.3f;
    public float damage = 4f;
    public float attackCooldown = 2.5f;
    public float attackTurnSpeed = 240f;
    public bool useEyeBeamAttack = true;
    public Color eyeBeamColor = new Color(1f, 0.15f, 0.15f, 1f);
    public float eyeChargeDuration = 0.2f;
    public float eyeBeamDuration = 0.22f;
    public float eyeGlowIntensity = 11f;
    public float eyeChargeGlowIntensity = 4f;
    public float eyeBeamWidth = 0.035f;
    public float eyeBeamTargetHeight = 0.9f;

    private NavMeshAgent agent;
    private int currentPoint = 0;
    private float waitTimer;
    private float lastAttackTime;
    private float lastSuccessfulAttackTime = -999f;
    private LineRenderer eyeBeam;
    private LineRenderer eyeBeamCore;
    private Light eyeGlow;
    private Light eyeHitFlash;
    private Transform eyeChargeOrb;
    private float eyeBeamStartTime = -999f;
    private float eyeBeamUntilTime;
    private float eyeChargeUntilTime;
    private float baseEyeGlowIntensity;
    private Transform eyeBeamRoot;

    private bool wasSeeingPlayer = false;

    private EnemyState state;

    public EnemyState CurrentState => state;
    public bool IsSeeingPlayer => wasSeeingPlayer;
    public float LastSuccessfulAttackTime => lastSuccessfulAttackTime;
    public NavMeshAgent Agent => agent;
    public Transform PlayerTarget => player;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        state = EnemyState.Patrol;

        agent.speed = patrolSpeed;
        SetupEyeAttackVisuals();

        if (patrolPoints.Length > 0)
            agent.destination = patrolPoints[currentPoint].position;
    }

    void Update()
    {
        if (player == null || eyePoint == null) return;

        bool canSee = CanSeePlayer();

        // 🔊 SOUND CONTROL
        if (canSee && !wasSeeingPlayer)
        {
            if (spottedAudio != null)
                spottedAudio.Play();
        }
        else if (!canSee && wasSeeingPlayer)
        {
            if (spottedAudio != null)
                spottedAudio.Stop();
        }

        wasSeeingPlayer = canSee;
        UpdateEyeAttackVisuals();

        switch (state)
        {
            case EnemyState.Patrol:
                Patrol();
                if (canSee)
                {
                    state = EnemyState.Chase;
                    agent.speed = chaseSpeed;
                }
                break;

            case EnemyState.Chase:
                Chase();

                if (!canSee)
                {
                    state = EnemyState.Patrol;
                    agent.speed = patrolSpeed;
                    GoToNextPoint();
                }

                if (Vector3.Distance(transform.position, player.position) <= attackRange)
                {
                    state = EnemyState.Attack;
                }
                break;

            case EnemyState.Attack:
                Attack();

                if (Vector3.Distance(transform.position, player.position) > attackRange)
                {
                    state = EnemyState.Chase;
                }
                break;
        }
    }

    // ---------- PATROL ----------
    void Patrol()
    {
        if (patrolPoints.Length == 0) return;

        if (!agent.pathPending && agent.remainingDistance < 0.5f)
        {
            waitTimer += Time.deltaTime;

            if (waitTimer >= waitTime)
            {
                GoToNextPoint();
                waitTimer = 0f;
            }
        }
    }

    void GoToNextPoint()
    {
        currentPoint = (currentPoint + 1) % patrolPoints.Length;
        agent.destination = patrolPoints[currentPoint].position;
    }

    // ---------- CHASE ----------
    void Chase()
    {
        agent.destination = player.position;
    }

    // ---------- ATTACK ----------
    void Attack()
    {
        if (!CanSeePlayer()) return;

        agent.ResetPath();
        FacePlayerHorizontally();

        if (Time.time >= lastAttackTime)
        {
            PerformAttack();
            lastAttackTime = Time.time + attackCooldown;
        }
    }

    // ---------- VISION ----------
    bool CanSeePlayer()
    {
        Vector3 dir = player.position - eyePoint.position;
        float distance = dir.magnitude;

        if (distance > viewDistance) return false;

        float angle = Vector3.Angle(transform.forward, dir);
        if (angle > viewAngle / 2) return false;

        RaycastHit hit;
        if (Physics.Raycast(eyePoint.position, dir.normalized, out hit, viewDistance))
        {
            if (hit.transform == player)
                return true;
        }

        return false;
    }

    void FacePlayerHorizontally()
    {
        Vector3 toPlayer = player.position - transform.position;
        toPlayer.y = 0f;

        if (toPlayer.sqrMagnitude < 0.001f)
            return;

        Quaternion targetRotation = Quaternion.LookRotation(toPlayer.normalized, Vector3.up);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, attackTurnSpeed * Time.deltaTime);
    }

    void SetupEyeAttackVisuals()
    {
        if (!useEyeBeamAttack || eyePoint == null)
            return;

        eyeGlow = eyePoint.GetComponent<Light>();
        if (eyeGlow == null)
        {
            GameObject lightObject = new GameObject("EnemyEyeGlow");
            lightObject.transform.SetParent(eyePoint, false);
            lightObject.transform.localPosition = Vector3.zero;

            eyeGlow = lightObject.AddComponent<Light>();
            eyeGlow.type = LightType.Point;
            eyeGlow.range = 2f;
            eyeGlow.shadows = LightShadows.None;
            eyeGlow.renderMode = LightRenderMode.Auto;
        }

        eyeGlow.color = eyeBeamColor;
        baseEyeGlowIntensity = eyeGlow.intensity > 0f ? eyeGlow.intensity : 0.15f;
        eyeGlow.intensity = baseEyeGlowIntensity;
        eyeGlow.range = Mathf.Max(eyeGlow.range, 2.5f);

        if (eyeBeamRoot == null)
        {
            Transform existingRoot = eyePoint.Find("EnemyEyeBeamRoot");
            if (existingRoot != null)
            {
                eyeBeamRoot = existingRoot;
            }
            else
            {
                GameObject beamRootObject = new GameObject("EnemyEyeBeamRoot");
                beamRootObject.transform.SetParent(eyePoint, false);
                beamRootObject.transform.localPosition = Vector3.zero;
                eyeBeamRoot = beamRootObject.transform;
            }
        }

        eyeBeam = EnsureBeamRenderer("OuterBeam");
        eyeBeamCore = EnsureBeamRenderer("CoreBeam");

        if (eyeBeam == null || eyeBeamCore == null)
            return;

        SetupBeamRenderer(
            eyeBeam,
            eyeBeamColor,
            eyeBeamWidth,
            eyeBeamWidth * 0.28f,
            new GradientColorKey(Color.white, 0f),
            new GradientColorKey(eyeBeamColor, 0.22f),
            new GradientColorKey(eyeBeamColor, 1f),
            new GradientAlphaKey(0.95f, 0f),
            new GradientAlphaKey(0.8f, 0.4f),
            new GradientAlphaKey(0.15f, 1f),
            new Keyframe(0f, 0.18f),
            new Keyframe(0.12f, 0.6f),
            new Keyframe(0.8f, 0.42f),
            new Keyframe(1f, 0.08f));

        SetupBeamRenderer(
            eyeBeamCore,
            Color.white,
            eyeBeamWidth * 0.16f,
            eyeBeamWidth * 0.04f,
            new GradientColorKey(Color.white, 0f),
            new GradientColorKey(new Color(1f, 0.92f, 0.92f, 1f), 0.35f),
            new GradientColorKey(new Color(1f, 0.55f, 0.55f, 1f), 1f),
            new GradientAlphaKey(1f, 0f),
            new GradientAlphaKey(0.95f, 0.45f),
            new GradientAlphaKey(0.2f, 1f),
            new Keyframe(0f, 0.08f),
            new Keyframe(0.14f, 0.32f),
            new Keyframe(0.8f, 0.2f),
            new Keyframe(1f, 0.03f));

        GameObject chargeOrbObject = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        chargeOrbObject.name = "EnemyEyeChargeOrb";
        chargeOrbObject.transform.SetParent(eyePoint, false);
        chargeOrbObject.transform.localPosition = Vector3.zero;
        chargeOrbObject.transform.localScale = Vector3.one * 0.06f;
        Destroy(chargeOrbObject.GetComponent<Collider>());

        Renderer chargeOrbRenderer = chargeOrbObject.GetComponent<Renderer>();
        Material chargeOrbMaterial = new Material(Shader.Find("Sprites/Default"));
        chargeOrbMaterial.color = Color.white;
        chargeOrbRenderer.material = chargeOrbMaterial;
        chargeOrbRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        chargeOrbRenderer.receiveShadows = false;
        eyeChargeOrb = chargeOrbObject.transform;
        eyeChargeOrb.gameObject.SetActive(false);

        eyeBeam.enabled = false;
        eyeBeamCore.enabled = false;

        GameObject hitFlashObject = new GameObject("EnemyEyeHitFlash");
        hitFlashObject.transform.SetParent(transform, false);
        eyeHitFlash = hitFlashObject.AddComponent<Light>();
        eyeHitFlash.type = LightType.Point;
        eyeHitFlash.color = eyeBeamColor;
        eyeHitFlash.range = 3f;
        eyeHitFlash.intensity = 0f;
        eyeHitFlash.shadows = LightShadows.None;
    }

    void PerformAttack()
    {
        eyeChargeUntilTime = Time.time + eyeChargeDuration;
        TriggerEyeBeam();

        PlayerHealth ph = player.GetComponent<PlayerHealth>();
        if (ph != null)
        {
            ph.TakeDamage(damage);
            Debug.Log("Enemy Hit Player");
            lastSuccessfulAttackTime = Time.time;
        }
    }

    void TriggerEyeBeam()
    {
        if (!useEyeBeamAttack || eyePoint == null)
            return;

        if (eyeBeam == null || eyeGlow == null)
            SetupEyeAttackVisuals();

        if (eyeBeam == null || eyeGlow == null)
            return;

        Vector3 start = eyePoint.position;
        Vector3 end = GetBeamTargetPosition();

        eyeBeam.enabled = true;
        eyeBeamCore.enabled = true;
        eyeBeam.SetPosition(0, start);
        eyeBeam.SetPosition(1, end);
        eyeBeamCore.SetPosition(0, start);
        eyeBeamCore.SetPosition(1, end);
        eyeBeamStartTime = Time.time;
        eyeBeamUntilTime = Time.time + eyeBeamDuration;
        eyeChargeUntilTime = Mathf.Max(eyeChargeUntilTime, Time.time + eyeChargeDuration);
    }

    void UpdateEyeAttackVisuals()
    {
        if (!useEyeBeamAttack || eyeGlow == null || eyeBeam == null || eyePoint == null)
            return;

        if (eyeBeamCore == null)
        {
            SetupEyeAttackVisuals();

            if (eyeBeamCore == null)
                return;
        }

        bool charging = Time.time < eyeChargeUntilTime && Time.time < eyeBeamStartTime;
        bool beamActive = Time.time < eyeBeamUntilTime;

        UpdateChargeOrb(charging);

        if (beamActive && player != null)
        {
            Vector3 start = eyePoint.position;
            Vector3 end = GetBeamTargetPosition();

            float jitter = 0.04f;
            Vector3 side = Vector3.Cross((end - start).normalized, Vector3.up);
            end += side * Mathf.Sin(Time.time * 80f) * jitter;

            eyeBeam.SetPosition(0, start);
            eyeBeam.SetPosition(1, end);
            eyeBeamCore.SetPosition(0, start);
            eyeBeamCore.SetPosition(1, end);

            float beamAge = Mathf.Clamp01((Time.time - eyeBeamStartTime) / Mathf.Max(eyeBeamDuration, 0.001f));
            float pulse = 0.9f + Mathf.Sin(Time.time * 65f) * 0.15f;
            eyeBeam.widthMultiplier = pulse * Mathf.Lerp(1.2f, 0.85f, beamAge);
            eyeBeamCore.widthMultiplier = (1.05f + Mathf.Sin(Time.time * 90f) * 0.08f) * Mathf.Lerp(1.15f, 0.9f, beamAge);

            if (eyeHitFlash != null)
            {
                eyeHitFlash.transform.position = end;
                eyeHitFlash.intensity = Mathf.Lerp(8f, 0f, beamAge);
            }
        }

        eyeBeam.enabled = beamActive;
        eyeBeamCore.enabled = beamActive;

        if (!beamActive && eyeHitFlash != null)
            eyeHitFlash.intensity = Mathf.Lerp(eyeHitFlash.intensity, 0f, Time.deltaTime * 20f);

        float targetGlow = baseEyeGlowIntensity;
        if (charging)
            targetGlow = eyeChargeGlowIntensity + Mathf.PingPong(Time.time * 6f, 1.25f);
        if (beamActive)
            targetGlow = eyeGlowIntensity;

        eyeGlow.intensity = Mathf.Lerp(eyeGlow.intensity, targetGlow, Time.deltaTime * 18f);
    }

    void SetupBeamRenderer(
        LineRenderer beamRenderer,
        Color baseColor,
        float startWidth,
        float endWidth,
        GradientColorKey colorKey0,
        GradientColorKey colorKey1,
        GradientColorKey colorKey2,
        GradientAlphaKey alphaKey0,
        GradientAlphaKey alphaKey1,
        GradientAlphaKey alphaKey2,
        Keyframe widthKey0,
        Keyframe widthKey1,
        Keyframe widthKey2,
        Keyframe widthKey3)
    {
        if (beamRenderer == null)
            return;

        beamRenderer.useWorldSpace = true;
        beamRenderer.alignment = LineAlignment.View;
        beamRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        beamRenderer.receiveShadows = false;
        beamRenderer.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off;
        beamRenderer.reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off;
        beamRenderer.textureMode = LineTextureMode.Stretch;
        beamRenderer.positionCount = 2;
        beamRenderer.startWidth = startWidth;
        beamRenderer.endWidth = endWidth;
        beamRenderer.numCapVertices = 2;
        beamRenderer.widthMultiplier = 1f;

        Material beamMaterial = new Material(Shader.Find("Sprites/Default"));
        beamMaterial.color = baseColor;
        beamRenderer.material = beamMaterial;

        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new[] { colorKey0, colorKey1, colorKey2 },
            new[] { alphaKey0, alphaKey1, alphaKey2 });
        beamRenderer.colorGradient = gradient;

        beamRenderer.widthCurve = new AnimationCurve(widthKey0, widthKey1, widthKey2, widthKey3);
    }

    LineRenderer EnsureBeamRenderer(string objectName)
    {
        if (eyeBeamRoot == null)
            return null;

        Transform existing = eyeBeamRoot.Find(objectName);
        if (existing != null)
        {
            LineRenderer existingRenderer = existing.GetComponent<LineRenderer>();
            if (existingRenderer != null)
                return existingRenderer;
        }

        GameObject beamObject = new GameObject(objectName);
        beamObject.transform.SetParent(eyeBeamRoot, false);
        beamObject.transform.localPosition = Vector3.zero;
        return beamObject.AddComponent<LineRenderer>();
    }

    void UpdateChargeOrb(bool charging)
    {
        if (eyeChargeOrb == null)
            return;

        if (!charging)
        {
            eyeChargeOrb.gameObject.SetActive(false);
            return;
        }

        eyeChargeOrb.gameObject.SetActive(true);

        float chargeProgress = 1f - Mathf.Clamp01((eyeChargeUntilTime - Time.time) / Mathf.Max(eyeChargeDuration, 0.001f));
        float pulse = 1f + Mathf.Sin(Time.time * 24f) * 0.12f;
        float size = Mathf.Lerp(0.05f, 0.17f, chargeProgress) * pulse;
        eyeChargeOrb.localScale = Vector3.one * size;

        Renderer orbRenderer = eyeChargeOrb.GetComponent<Renderer>();
        if (orbRenderer != null)
        {
            Color orbColor = Color.Lerp(new Color(1f, 0.6f, 0.6f, 0.8f), Color.white, chargeProgress);
            orbRenderer.material.color = orbColor;
        }
    }

    Vector3 GetBeamTargetPosition()
    {
        if (player == null)
            return eyePoint != null ? eyePoint.position + transform.forward : transform.position + transform.forward;

        Collider playerCollider = player.GetComponent<Collider>();
        if (playerCollider != null)
            return playerCollider.bounds.center;

        CharacterController controller = player.GetComponent<CharacterController>();
        if (controller != null)
            return player.position + controller.center;

        return player.position + Vector3.up * eyeBeamTargetHeight;
    }

}
