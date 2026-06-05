using System.Collections;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameObject victoryMessage;
    public int requiredEnemyKills = 2;
    public string levelUpText = "LVL UP";
    public string nextLevelSceneName = "Level2";
    public int nextLevelVariant = 0;
    public Vector3 nextPortalPosition = new Vector3(0f, 2.08f, 5f);
    public Material nextPortalMaterial;
    public bool unlockDoubleShot = true;
    public bool unlockFastShooting = false;

    private int defeatedEnemies = 0;
    private bool levelCompleted = false;

    public void EnemyDied()
    {
        if (levelCompleted)
        {
            return;
        }

        defeatedEnemies++;

        if (defeatedEnemies >= requiredEnemyKills)
        {
            CompleteLevel();
        }
    }

    private void CompleteLevel()
    {
        levelCompleted = true;
        ShowFloatingTextOverPlayer(levelUpText, 2f);
        UnlockPlayerUpgrade();

        if (!string.IsNullOrWhiteSpace(nextLevelSceneName))
        {
            CreateNextLevelPortal();
        }
    }

    private void UnlockPlayerUpgrade()
    {
        AttackSystem playerAttack = FindFirstObjectByType<AttackSystem>();

        if (playerAttack != null)
        {
            if (unlockDoubleShot)
            {
                playerAttack.UnlockDoubleShot();
            }

            if (unlockFastShooting)
            {
                playerAttack.UnlockFastShooting();
            }
        }
    }

    private void CreateNextLevelPortal()
    {
        GameObject portal = GameObject.CreatePrimitive(PrimitiveType.Quad);
        portal.name = "NextLevelPortal";
        portal.transform.position = nextPortalPosition;
        portal.transform.localScale = new Vector3(3f, 3f, 1f);

        Renderer renderer = portal.GetComponent<Renderer>();
        renderer.material = nextPortalMaterial != null ? nextPortalMaterial : CreateFallbackPortalMaterial();

        Collider collider = portal.GetComponent<Collider>();
        if (collider != null)
        {
            Destroy(collider);
        }

        BoxCollider trigger = portal.AddComponent<BoxCollider>();
        trigger.isTrigger = true;
        trigger.size = new Vector3(1f, 1f, 1.2f);

        LevelExitPortal exitPortal = portal.AddComponent<LevelExitPortal>();
        exitPortal.targetSceneName = nextLevelSceneName;
        exitPortal.targetLevelVariant = nextLevelVariant;

        GameObject lightObject = new GameObject("NextLevelPortal_Light");
        lightObject.transform.SetParent(portal.transform);
        lightObject.transform.localPosition = new Vector3(0f, 2.2f, 0f);

        Light portalLight = lightObject.AddComponent<Light>();
        portalLight.type = LightType.Point;
        portalLight.color = new Color(0.55f, 0.25f, 1f);
        portalLight.intensity = 2.5f;
        portalLight.range = 6f;
    }

    private void ShowFloatingTextOverPlayer(string message, float duration)
    {
        Transform player = FindPlayerTransform();

        if (player == null)
        {
            ShowMessage(message, duration);
            return;
        }

        GameObject textObject = new GameObject("Floating Level Up Text");
        textObject.transform.position = player.position + Vector3.up * 2.6f;

        TextMeshPro text = textObject.AddComponent<TextMeshPro>();
        text.text = message;
        text.alignment = TextAlignmentOptions.Center;
        text.fontSize = 4f;
        text.color = new Color(1f, 0.86f, 0.18f, 1f);
        text.outlineWidth = 0.25f;
        text.outlineColor = new Color(0.12f, 0.02f, 0.2f, 1f);

        StartCoroutine(FloatTextRoutine(textObject.transform, player, duration));
    }

    private IEnumerator FloatTextRoutine(Transform textTransform, Transform target, float duration)
    {
        float timer = 0f;
        Camera mainCamera = Camera.main;

        while (timer < duration && textTransform != null && target != null)
        {
            timer += Time.deltaTime;
            textTransform.position = target.position + Vector3.up * (2.6f + timer * 0.25f);

            if (mainCamera != null)
            {
                Vector3 direction = textTransform.position - mainCamera.transform.position;
                textTransform.rotation = Quaternion.LookRotation(direction);
            }

            yield return null;
        }

        if (textTransform != null)
        {
            Destroy(textTransform.gameObject);
        }
    }

    private Transform FindPlayerTransform()
    {
        GameObject player = GameObject.Find("Player");
        return player != null ? player.transform : null;
    }

    private void ShowMessage(string message, float duration)
    {
        if (victoryMessage == null)
        {
            return;
        }

        TMP_Text text = victoryMessage.GetComponent<TMP_Text>();

        if (text != null)
        {
            text.text = message;
        }

        victoryMessage.SetActive(true);
        StartCoroutine(HideMessageAfterDelay(duration));
    }

    private IEnumerator HideMessageAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);

        if (victoryMessage != null)
        {
            victoryMessage.SetActive(false);
        }
    }

    private Shader GetDefaultShader()
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");

        if (shader == null)
        {
            shader = Shader.Find("Standard");
        }

        return shader;
    }

    private Material CreateFallbackPortalMaterial()
    {
        Material material = new Material(GetDefaultShader());
        material.color = new Color(0.25f, 0.05f, 0.8f, 0.85f);
        return material;
    }
}
