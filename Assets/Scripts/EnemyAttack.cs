using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    public float damage = 10f;   // ✅ ADD THIS
    public float attackRange = 2f;
    public float attackCooldown = 1.5f;

    public Transform player;

    private float lastAttackTime;

    void Update()
    {
        if (player == null) return;

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance <= attackRange && Time.time >= lastAttackTime)
        {
            Attack();
            lastAttackTime = Time.time + attackCooldown;
        }
    }

    void Attack()
    {
        PlayerHealth ph = player.GetComponent<PlayerHealth>();

        if (ph != null)
        {
            ph.TakeDamage(damage);
            Debug.Log("Enemy attacked player!");
        }
    }
}