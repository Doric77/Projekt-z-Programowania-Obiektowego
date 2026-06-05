using UnityEngine;
using UnityEngine.SceneManagement;

public class Level3Setup : MonoBehaviour
{
    private static readonly Vector3[] BossPositions =
    {
        new Vector3(0f, 0f, -4.5f),
        new Vector3(0f, 0f, 4.5f)
    };

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Bootstrap()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        OnSceneLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        bool shouldSetupLevel3 = scene.name == "Level3"
            || (scene.name == "SampleScene" && LevelExitPortal.requestedLevelVariant == 3);

        if (!shouldSetupLevel3 || FindFirstObjectByType<Level3Setup>() != null)
        {
            return;
        }

        LevelExitPortal.requestedLevelVariant = 0;
        new GameObject("Level3Setup").AddComponent<Level3Setup>();
    }

    private void Awake()
    {
        SetupLevel();
    }

    private void SetupLevel()
    {
        Transform player = FindPlayer();
        EnsureCamera(player);
        RemoveSkeletonEnemy();

        GameObject bossTemplate = GameObject.Find("BOSS");

        if (bossTemplate != null)
        {
            CreateNecromancers(bossTemplate, player);
        }

        GameManager manager = FindFirstObjectByType<GameManager>();

        if (manager != null)
        {
            manager.requiredEnemyKills = BossPositions.Length;
            manager.levelUpText = "KONIEC GRY";
            manager.nextLevelSceneName = "";
            manager.unlockDoubleShot = false;
            manager.unlockFastShooting = false;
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

    private void RemoveSkeletonEnemy()
    {
        GameObject enemy = GameObject.Find("Enemy");

        if (enemy != null)
        {
            enemy.SetActive(false);
            Destroy(enemy);
        }
    }

    private void CreateNecromancers(GameObject bossTemplate, Transform player)
    {
        for (int i = 0; i < BossPositions.Length; i++)
        {
            GameObject boss = i == 0
                ? bossTemplate
                : Instantiate(bossTemplate);

            boss.name = "Necromancer_" + (i + 1);
            boss.transform.position = BossPositions[i];
            boss.transform.localScale = Vector3.one * 1.8f;
            boss.SetActive(true);

            HealthSystem health = boss.GetComponent<HealthSystem>();

            if (health != null)
            {
                health.maxHealth = 18;
            }

            BossShooter shooter = boss.GetComponent<BossShooter>();

            if (shooter != null)
            {
                shooter.player = player;
                shooter.fireRate = 1.4f;
            }
        }
    }
}
