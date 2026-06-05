using UnityEngine;

public class AttackSystem : MonoBehaviour
{
    private static bool doubleShotUnlockedGlobally = false;
    private static bool fastShootingUnlockedGlobally = false;
    private const float FastShootCooldown = 0.35f;

    [Header("Melee")]
    public float attackRange = 2f;
    public int attackDamage = 1;

    [Header("Bow")]
    public GameObject arrowPrefab;
    public float shootCooldown = 1f;
    public bool doubleShotUnlocked = false;
    public float doubleShotAngle = 22f;
    public float doubleShotSideOffset = 0.55f;

    private float currentCooldown = 0f;

    private void Start()
    {
        doubleShotUnlocked = doubleShotUnlockedGlobally;

        if (fastShootingUnlockedGlobally)
        {
            shootCooldown = Mathf.Min(shootCooldown, FastShootCooldown);
        }
    }

    private void Update()
    {
        if (currentCooldown > 0f)
        {
            currentCooldown -= Time.deltaTime;
        }

        if (Input.GetMouseButtonDown(0))
        {
            Attack();
        }

        if (Input.GetMouseButtonDown(1) && currentCooldown <= 0f)
        {
            AimAndShoot();
            currentCooldown = shootCooldown;
        }
    }

    private void Attack()
    {
        Collider[] hitObjects = Physics.OverlapSphere(transform.position, attackRange);

        foreach (Collider hit in hitObjects)
        {
            HealthSystem enemyHealth = hit.GetComponent<HealthSystem>();

            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(attackDamage);
            }
        }
    }

    private void AimAndShoot()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        Plane groundPlane = new Plane(Vector3.up, Vector3.zero);

        if (groundPlane.Raycast(ray, out float hitDistance))
        {
            Vector3 targetPoint = ray.GetPoint(hitDistance);
            Vector3 lookPoint = new Vector3(targetPoint.x, transform.position.y, targetPoint.z);
            transform.LookAt(lookPoint);
        }

        Vector3 spawnPosition = transform.position + new Vector3(0f, 0.2f, 0f) + transform.forward * 1.5f;

        if (doubleShotUnlocked)
        {
            Vector3 leftSpawnPosition = spawnPosition - transform.right * doubleShotSideOffset;
            Vector3 rightSpawnPosition = spawnPosition + transform.right * doubleShotSideOffset;

            Shoot(leftSpawnPosition, transform.rotation * Quaternion.Euler(0f, -doubleShotAngle, 0f));
            Shoot(rightSpawnPosition, transform.rotation * Quaternion.Euler(0f, doubleShotAngle, 0f));
        }
        else
        {
            Shoot(spawnPosition, transform.rotation);
        }
    }

    private void Shoot(Vector3 spawnPosition, Quaternion rotation)
    {
        Instantiate(arrowPrefab, spawnPosition, rotation);
    }

    public void UnlockDoubleShot()
    {
        doubleShotUnlocked = true;
        doubleShotUnlockedGlobally = true;
    }

    public void UnlockFastShooting()
    {
        fastShootingUnlockedGlobally = true;
        shootCooldown = Mathf.Min(shootCooldown, FastShootCooldown);
    }
}
