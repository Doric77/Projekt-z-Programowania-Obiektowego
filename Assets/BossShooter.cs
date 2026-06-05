using UnityEngine;

public class BossShooter : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform player;
    public float fireRate = 2f;

    private float timer = 0f;

    void Update()
    {
        if (player == null) return;

        transform.LookAt(player.position);

        timer += Time.deltaTime;

        if (timer >= fireRate)
        {
            Shoot();
            timer = 0f;
        }
    }

    void Shoot()
    {
        Vector3 spawnPosition = transform.position + new Vector3(0, 1, 0) + transform.forward * 2f;

        Instantiate(bulletPrefab, spawnPosition, transform.rotation);
    }
}
