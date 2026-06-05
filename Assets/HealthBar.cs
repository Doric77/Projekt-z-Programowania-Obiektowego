using UnityEngine;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private Vector3 offset = new Vector3(0f, 2f, 0f);
    [SerializeField] private Vector2 size = new Vector2(1.4f, 0.15f);

    private Transform barRoot;
    private Transform fillBar;
    private Camera mainCamera;

    private void Awake()
    {
        mainCamera = Camera.main;
        CreateBar();
    }

    private void LateUpdate()
    {
        if (barRoot == null)
        {
            return;
        }

        barRoot.position = transform.position + offset;

        if (mainCamera != null)
        {
            barRoot.rotation = mainCamera.transform.rotation;
        }
    }

    private void OnDestroy()
    {
        if (barRoot != null)
        {
            Destroy(barRoot.gameObject);
        }
    }

    public void SetHealth(int currentHealth, int maxHealth)
    {
        float healthPercent = Mathf.Clamp01((float)currentHealth / Mathf.Max(1, maxHealth));

        fillBar.localScale = new Vector3(size.x * healthPercent, size.y, 0.05f);
        fillBar.localPosition = new Vector3(-size.x * (1f - healthPercent) / 2f, 0f, -0.01f);
    }

    private void CreateBar()
    {
        barRoot = new GameObject("HealthBar").transform;
        barRoot.SetParent(null);
        barRoot.localScale = Vector3.one;

        Transform background = CreatePart("Background", Color.red);
        background.localScale = new Vector3(size.x, size.y, 0.05f);

        fillBar = CreatePart("Fill", Color.green);
        fillBar.localScale = new Vector3(size.x, size.y, 0.05f);
        fillBar.localPosition = new Vector3(0f, 0f, -0.01f);
    }

    private Transform CreatePart(string partName, Color color)
    {
        GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
        part.name = partName;
        part.transform.SetParent(barRoot);
        part.transform.localPosition = Vector3.zero;
        part.transform.localRotation = Quaternion.identity;

        Collider collider = part.GetComponent<Collider>();
        if (collider != null)
        {
            Destroy(collider);
        }

        Renderer renderer = part.GetComponent<Renderer>();
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null)
        {
            shader = Shader.Find("Standard");
        }

        renderer.material = new Material(shader);
        renderer.material.color = color;

        return part.transform;
    }
}
