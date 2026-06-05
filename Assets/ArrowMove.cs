using UnityEngine;

public class ArrowMove : MonoBehaviour
{
    public float speed = 15f;
    public int damage = 2;

    void Start()
    {
        Destroy(gameObject, 3f);
    }

    void Update()
    {
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }

    void OnCollisionEnter(Collision collision)
    {
        HealthSystem enemyHealth = collision.gameObject.GetComponent<HealthSystem>();

        if (enemyHealth != null)
        {
            enemyHealth.TakeDamage(damage);
        }

        Destroy(gameObject);
    }
}
