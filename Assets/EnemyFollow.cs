using UnityEngine;

public class EnemyFollow : MonoBehaviour
{
    public Transform player;
    public float speed = 3f;

    public float attackDistance = 1.5f;

    private float attackTimer = 0f;
    public float attackCooldown = 1f;

    void Update()
    {
        if (player == null) return;

        if (attackTimer > 0)
        {
            attackTimer -= Time.deltaTime;
        }

        Vector3 lookPoint = new Vector3(player.position.x, transform.position.y, player.position.z);
        transform.LookAt(lookPoint);

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        if (distanceToPlayer > attackDistance)
        {
            transform.Translate(Vector3.forward * speed * Time.deltaTime);
        }
        else
        {
            if (attackTimer <= 0)
            {
                PlayerHealth healthScript = player.GetComponent<PlayerHealth>();
                if (healthScript != null)
                {
                    healthScript.TakeDamage(1);
                    attackTimer = attackCooldown;
                }
            }
        }
    }
}
