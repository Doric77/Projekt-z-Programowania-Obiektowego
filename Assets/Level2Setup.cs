using UnityEngine;
using UnityEngine.SceneManagement;

public class Level2Setup : MonoBehaviour
{
    private static readonly Vector3[] EnemyPositions =
    {
        new Vector3(-3.5f, 0.5f, 4.5f),
        new Vector3(3.5f, 0.5f, 4.5f),
        new Vector3(-3.5f, 0.5f, -4.5f),
        new Vector3(3.5f, 0.5f, -4.5f)
    };

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Bootstrap()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        OnSceneLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name != "Level2" || FindFirstObjectByType<Level2Setup>() != null)
        {
            return;
        }

        new GameObject("Level2Setup").AddComponent<Level2Setup>();
    }

    private void Awake()
    {
        SetupLevel();
    }

    private void SetupLevel()
    {
        Transform player = FindPlayer();
        EnsureCamera(player);
        RemoveNecromancerBoss();

        GameObject enemyTemplate = GameObject.Find("Enemy");

        if (enemyTemplate != null)
        {
            CreateSkeletonEnemies(enemyTemplate, player);
        }

        GameManager manager = FindFirstObjectByType<GameManager>();

        if (manager != null)
        {
            manager.requiredEnemyKills = EnemyPositions.Length;
            manager.levelUpText = "LVL UP 3";
            manager.nextLevelSceneName = "SampleScene";
            manager.nextLevelVariant = 3;
            manager.unlockDoubleShot = false;
            manager.unlockFastShooting = true;
        }
    }

    private Transform FindPlayer()
    {
        GameObject playerObject = GameObject.Find("Player");
        return playerObject != null ? playerObject.transform : null;
    }

    private void EnsureCamera(Transform player)
    {
        Camera camera = Camera.main;

        if (camera == null)
        {
            GameObject cameraObject = GameObject.Find("Main Camera");

            if (cameraObject != null)
            {
                camera = cameraObject.GetComponent<Camera>();
            }
        }

        if (camera == null)
        {
            GameObject cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            camera = cameraObject.AddComponent<Camera>();
            cameraObject.AddComponent<AudioListener>();
        }

        camera.enabled = true;
        camera.targetTexture = null;
        camera.targetDisplay = 0;
        camera.clearFlags = CameraClearFlags.Skybox;
        camera.transform.rotation = Quaternion.Euler(45f, 0f, 0f);

        CameraFollow follow = camera.GetComponent<CameraFollow>();

        if (follow == null)
        {
            follow = camera.gameObject.AddComponent<CameraFollow>();
        }

        follow.target = player;
        follow.offset = new Vector3(0f, 10f, -10f);

        if (player != null)
        {
            camera.transform.position = player.position + follow.offset;
        }
        else
        {
            camera.transform.position = new Vector3(0f, 10f, -10f);
        }
    }

    private void RemoveNecromancerBoss()
    {
        GameObject boss = GameObject.Find("BOSS");

        if (boss != null)
        {
            boss.SetActive(false);
            Destroy(boss);
        }
    }

    private void CreateSkeletonEnemies(GameObject enemyTemplate, Transform player)
    {
        for (int i = 0; i < EnemyPositions.Length; i++)
        {
            GameObject enemy = i == 0
                ? enemyTemplate
                : Instantiate(enemyTemplate);

            enemy.name = "Skeleton_" + (i + 1);
            enemy.transform.position = EnemyPositions[i];
            enemy.transform.rotation = Quaternion.identity;
            enemy.transform.localScale = Vector3.one;
            enemy.SetActive(true);

            HealthSystem health = enemy.GetComponent<HealthSystem>();

            if (health != null)
            {
                health.maxHealth = 4;
            }

            EnemyFollow follow = enemy.GetComponent<EnemyFollow>();

            if (follow != null)
            {
                follow.player = player;
                follow.speed = 3.2f;
                follow.attackDistance = 1.5f;
            }
        }
    }
}
