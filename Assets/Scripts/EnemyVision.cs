using UnityEngine;

public class EnemyVision : MonoBehaviour
{
    public float viewDistance = 15f;
    public float viewAngle = 120f;

    public Transform player;
    public Transform eyePoint;

    public bool canSeePlayer; // ✅ THIS LINE FIXES YOUR ERROR

    void Update()
    {
        if (player == null || eyePoint == null) return;

        Vector3 direction = player.position - eyePoint.position;
        float distance = direction.magnitude;

        canSeePlayer = false;

        if (distance <= viewDistance)
        {
            float angle = Vector3.Angle(transform.forward, direction);

            if (angle <= viewAngle / 2)
            {
                RaycastHit hit;

                if (Physics.Raycast(eyePoint.position, direction.normalized, out hit, viewDistance))
                {
                    if (hit.collider.transform == player)
                    {
                        canSeePlayer = true;
                    }
                }
            }
        }
    }
}