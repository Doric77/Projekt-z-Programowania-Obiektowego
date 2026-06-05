using UnityEngine;

public class HealthSystem : MonoBehaviour
{
    public int maxHealth = 3;

    private int currentHealth;
    private bool isDead = false;
    private HealthBar healthBar;

    void Start()
    {
        currentHealth = maxHealth;
        healthBar = GetComponent<HealthBar>();

        if (healthBar == null)
        {
            healthBar = gameObject.AddComponent<HealthBar>();
        }

        healthBar.SetHealth(currentHealth, maxHealth);
    }

    public void TakeDamage(int damageAmount)
    {
        if (isDead)
        {
            return;
        }

        currentHealth -= damageAmount;
        healthBar.SetHealth(currentHealth, maxHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        if (isDead)
        {
            return;
        }

        isDead = true;
        Debug.Log("Przeciwnik pokonany!");

        GameManager manager = FindFirstObjectByType<GameManager>();
        if (manager != null)
        {
            manager.EnemyDied();
        }

        Destroy(gameObject);
    }
}
