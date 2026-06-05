using UnityEngine;

public class ForestGenerator : MonoBehaviour
{
    [Header("Forest area")]
    [SerializeField] private int seed = 12345;
    [SerializeField] private int treeCount = 80;
    [SerializeField] private Vector2 playAreaSize = new Vector2(24f, 24f);
    [SerializeField] private float forestMinDistance = 4f;
    [SerializeField] private float forestMaxDistance = 22f;

    [Header("Tree look")]
    [SerializeField] private Vector2 trunkHeightRange = new Vector2(1.3f, 2.5f);
    [SerializeField] private Vector2 crownSizeRange = new Vector2(1.3f, 2.4f);
    [SerializeField] private bool generateOnStart = true;

    private const string GeneratedRootName = "Generated_Forest";

    private Material trunkMaterial;
    private Material crownMaterial;

    private void Start()
    {
        if (generateOnStart)
        {
            GenerateForest();
        }
    }

    [ContextMenu("Generate Forest")]
    public void GenerateForest()
    {
        ClearForest();
        CreateMaterials();

        Transform forestRoot = new GameObject(GeneratedRootName).transform;
        forestRoot.SetParent(transform);
        forestRoot.localPosition = Vector3.zero;

        Random.State previousState = Random.state;
        Random.InitState(seed);

        for (int i = 0; i < treeCount; i++)
        {
            Vector3 position = GetRandomForestPosition();
            CreateTree(forestRoot, position, i + 1);
        }

        Random.state = previousState;
    }

    [ContextMenu("Fit Area To Sciana Walls")]
    public void FitAreaToScianaWalls()
    {
        Collider[] colliders = FindObjectsByType<Collider>(FindObjectsSortMode.None);
        bool foundWall = false;
        Bounds wallBounds = new Bounds(Vector3.zero, Vector3.zero);

        foreach (Collider collider in colliders)
        {
            if (!collider.gameObject.name.StartsWith("Sciana"))
            {
                continue;
            }

            if (!foundWall)
            {
                wallBounds = collider.bounds;
                foundWall = true;
            }
            else
            {
                wallBounds.Encapsulate(collider.bounds);
            }
        }

        if (!foundWall)
        {
            Debug.LogWarning("ForestGenerator: nie znaleziono scian o nazwie zaczynajacej sie od 'Sciana'.");
            return;
        }

        playAreaSize = new Vector2(wallBounds.size.x, wallBounds.size.z);
        transform.position = wallBounds.center;
        transform.position = new Vector3(transform.position.x, 0f, transform.position.z);
    }

    [ContextMenu("Clear Forest")]
    public void ClearForest()
    {
        Transform existingForest = transform.Find(GeneratedRootName);
        if (existingForest == null)
        {
            return;
        }

        if (Application.isPlaying)
        {
            Destroy(existingForest.gameObject);
        }
        else
        {
            DestroyImmediate(existingForest.gameObject);
        }
    }

    private Vector3 GetRandomForestPosition()
    {
        float halfWidth = playAreaSize.x / 2f;
        float halfDepth = playAreaSize.y / 2f;

        for (int attempt = 0; attempt < 40; attempt++)
        {
            float x = Random.Range(-halfWidth - forestMaxDistance, halfWidth + forestMaxDistance);
            float z = Random.Range(-halfDepth - forestMaxDistance, halfDepth + forestMaxDistance);

            bool outsidePlayAreaX = Mathf.Abs(x) > halfWidth + forestMinDistance;
            bool outsidePlayAreaZ = Mathf.Abs(z) > halfDepth + forestMinDistance;

            if (outsidePlayAreaX || outsidePlayAreaZ)
            {
                return new Vector3(x, 0f, z);
            }
        }

        int side = Random.Range(0, 4);
        float fallbackX = Random.Range(-halfWidth - forestMaxDistance, halfWidth + forestMaxDistance);
        float fallbackZ = Random.Range(-halfDepth - forestMaxDistance, halfDepth + forestMaxDistance);

        if (side == 0) fallbackZ = halfDepth + forestMinDistance;
        if (side == 1) fallbackZ = -halfDepth - forestMinDistance;
        if (side == 2) fallbackX = halfWidth + forestMinDistance;
        if (side == 3) fallbackX = -halfWidth - forestMinDistance;

        return new Vector3(fallbackX, 0f, fallbackZ);
    }

    private void CreateTree(Transform parent, Vector3 position, int number)
    {
        GameObject tree = new GameObject("Tree_" + number);
        tree.transform.SetParent(parent);
        tree.transform.localPosition = position;
        tree.transform.localRotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);

        float trunkHeight = Random.Range(trunkHeightRange.x, trunkHeightRange.y);
        float trunkRadius = Random.Range(0.18f, 0.35f);
        float crownSize = Random.Range(crownSizeRange.x, crownSizeRange.y);

        GameObject trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        trunk.name = "Trunk";
        trunk.transform.SetParent(tree.transform);
        trunk.transform.localPosition = new Vector3(0f, trunkHeight / 2f, 0f);
        trunk.transform.localScale = new Vector3(trunkRadius, trunkHeight / 2f, trunkRadius);
        trunk.GetComponent<Renderer>().sharedMaterial = trunkMaterial;

        GameObject crown = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        crown.name = "Crown";
        crown.transform.SetParent(tree.transform);
        crown.transform.localPosition = new Vector3(0f, trunkHeight + crownSize * 0.35f, 0f);
        crown.transform.localScale = new Vector3(crownSize, crownSize * 0.9f, crownSize);
        crown.GetComponent<Renderer>().sharedMaterial = crownMaterial;

        RemoveCollider(trunk);
        RemoveCollider(crown);
    }

    private void CreateMaterials()
    {
        if (trunkMaterial == null)
        {
            trunkMaterial = new Material(GetDefaultShader());
            trunkMaterial.color = new Color(0.36f, 0.2f, 0.1f);
        }

        if (crownMaterial == null)
        {
            crownMaterial = new Material(GetDefaultShader());
            crownMaterial.color = new Color(0.12f, 0.45f, 0.16f);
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

    private void RemoveCollider(GameObject gameObject)
    {
        Collider collider = gameObject.GetComponent<Collider>();
        if (collider == null)
        {
            return;
        }

        if (Application.isPlaying)
        {
            Destroy(collider);
        }
        else
        {
            DestroyImmediate(collider);
        }
    }
}
