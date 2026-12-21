using UnityEngine;

public class PrototypeWorldBuilder : MonoBehaviour
{
    [Header("World")]
    [SerializeField] private int blockCount = 5;
    [SerializeField] private float blockSpacing = 24f;
    [SerializeField] private float roadWidth = 10f;

    [Header("Startup")]
    [SerializeField] private bool buildOnStart = true;
    [SerializeField] private bool createMotorcycle = true;

    private Material roadMaterial;
    private Material groundMaterial;
    private Material sidewalkMaterial;
    private Material[] buildingMaterials;

    private void Start()
    {
        if (!buildOnStart) return;
        CreateMaterials();
        BuildGroundAndRoads();
        BuildBuildings();
        if (createMotorcycle) BuildMotorcycle();
    }

    private void CreateMaterials()
    {
        roadMaterial = MakeMaterial(new Color(0.12f, 0.13f, 0.15f));
        groundMaterial = MakeMaterial(new Color(0.28f, 0.38f, 0.25f));
        sidewalkMaterial = MakeMaterial(new Color(0.48f, 0.48f, 0.45f));
        buildingMaterials = new[]
        {
            MakeMaterial(new Color(0.72f, 0.66f, 0.55f)),
            MakeMaterial(new Color(0.62f, 0.68f, 0.72f)),
            MakeMaterial(new Color(0.75f, 0.73f, 0.66f)),
            MakeMaterial(new Color(0.55f, 0.59f, 0.55f))
        };
    }

    private Material MakeMaterial(Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        Material material = new Material(shader);
        material.color = color;
        return material;
    }

    private void BuildGroundAndRoads()
    {
        float worldSize = blockCount * blockSpacing + 30f;
        CreatePrimitive("Ground", PrimitiveType.Plane, Vector3.zero,
            new Vector3(worldSize / 10f, 1f, worldSize / 10f), groundMaterial, true);

        for (int i = -blockCount / 2; i <= blockCount / 2; i++)
        {
            float position = i * blockSpacing;
            CreatePrimitive("Road_NS_" + i, PrimitiveType.Cube,
                new Vector3(position, 0.025f, 0f),
                new Vector3(roadWidth, 0.05f, worldSize), roadMaterial, true);
            CreatePrimitive("Road_EW_" + i, PrimitiveType.Cube,
                new Vector3(0f, 0.03f, position),
                new Vector3(worldSize, 0.05f, roadWidth), roadMaterial, true);

            CreatePrimitive("Sidewalk_NS_A_" + i, PrimitiveType.Cube,
                new Vector3(position - roadWidth * 0.62f, 0.12f, 0f),
                new Vector3(2f, 0.22f, worldSize), sidewalkMaterial, true);
            CreatePrimitive("Sidewalk_NS_B_" + i, PrimitiveType.Cube,
                new Vector3(position + roadWidth * 0.62f, 0.12f, 0f),
                new Vector3(2f, 0.22f, worldSize), sidewalkMaterial, true);
        }
    }

    private void BuildBuildings()
    {
        for (int x = -blockCount / 2; x <= blockCount / 2; x++)
        {
            for (int z = -blockCount / 2; z <= blockCount / 2; z++)
            {
                if (Mathf.Abs(x) + Mathf.Abs(z) < 2) continue;

                float offsetX = x * blockSpacing;
                float offsetZ = z * blockSpacing;
                float height = 5f + Mathf.Abs((x * 17 + z * 11) % 9);
                float width = 7f + Mathf.Abs((x * 3 + z * 5) % 4);

                GameObject building = CreatePrimitive(
                    "Building_" + x + "_" + z,
                    PrimitiveType.Cube,
                    new Vector3(offsetX + 8f, height / 2f, offsetZ + 8f),
                    new Vector3(width, height, 8f),
                    buildingMaterials[Mathf.Abs(x + z) % buildingMaterials.Length],
                    true);

                building.transform.SetParent(transform, true);
            }
        }
    }

    private void BuildMotorcycle()
    {
        GameObject bike = new GameObject("Prototype_Motorcycle");
        bike.transform.position = new Vector3(0f, 1.1f, -4f);

        Rigidbody body = bike.AddComponent<Rigidbody>();
        body.mass = 180f;
        body.drag = 0.08f;
        body.angularDrag = 2.2f;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode.Continuous;

        BoxCollider collider = bike.AddComponent<BoxCollider>();
        collider.center = new Vector3(0f, 0.05f, 0f);
        collider.size = new Vector3(0.65f, 0.8f, 1.8f);

        MotorcycleController controller = bike.AddComponent<MotorcycleController>();
        bike.AddComponent<MotorcycleAudioController>();

        Material frame = MakeMaterial(new Color(0.12f, 0.14f, 0.18f));
        Material accent = MakeMaterial(new Color(0.85f, 0.12f, 0.08f));
        Material rubber = MakeMaterial(new Color(0.035f, 0.035f, 0.04f));
        Material metal = MakeMaterial(new Color(0.55f, 0.58f, 0.62f));

        VisualPart("FuelTank", PrimitiveType.Sphere, bike.transform,
            new Vector3(0f, 0.55f, 0.1f), new Vector3(0.65f, 0.48f, 0.8f), accent);
        VisualPart("Seat", PrimitiveType.Cube, bike.transform,
            new Vector3(0f, 0.78f, -0.48f), new Vector3(0.48f, 0.16f, 0.72f), frame);
        VisualPart("Engine", PrimitiveType.Cube, bike.transform,
            new Vector3(0f, 0.05f, -0.05f), new Vector3(0.48f, 0.48f, 0.55f), metal);
        VisualPart("FrontWheel", PrimitiveType.Cylinder, bike.transform,
            new Vector3(0f, -0.48f, 0.85f), new Vector3(0.22f, 0.12f, 0.22f), rubber,
            Quaternion.Euler(0f, 0f, 90f));
        VisualPart("RearWheel", PrimitiveType.Cylinder, bike.transform,
            new Vector3(0f, -0.48f, -0.8f), new Vector3(0.22f, 0.12f, 0.22f), rubber,
            Quaternion.Euler(0f, 0f, 90f));
        VisualPart("Handlebar", PrimitiveType.Cube, bike.transform,
            new Vector3(0f, 0.85f, 0.78f), new Vector3(1.0f, 0.08f, 0.08f), metal);
        VisualPart("Headlight", PrimitiveType.Sphere, bike.transform,
            new Vector3(0f, 0.48f, 0.94f), new Vector3(0.22f, 0.22f, 0.12f),
            MakeMaterial(new Color(1f, 0.9f, 0.55f)));

        Camera mainCamera = Camera.main;
        if (mainCamera == null)
        {
            GameObject cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            mainCamera = cameraObject.AddComponent<Camera>();
            cameraObject.AddComponent<AudioListener>();
        }

        MotorcycleCameraFollow follow = mainCamera.GetComponent<MotorcycleCameraFollow>();
        if (follow == null) follow = mainCamera.gameObject.AddComponent<MotorcycleCameraFollow>();
        follow.SetTarget(bike.transform);

        GameObject uiObject = new GameObject("MotorcycleTouchUI");
        MotorcycleTouchUI touchUI = uiObject.AddComponent<MotorcycleTouchUI>();
        touchUI.Initialize(bike.GetComponent<MotorcycleController>());
    }

    private GameObject CreatePrimitive(string objectName, PrimitiveType type,
        Vector3 position, Vector3 scale, Material material, bool keepCollider)
    {
        GameObject item = GameObject.CreatePrimitive(type);
        item.name = objectName;
        item.transform.position = position;
        item.transform.localScale = scale;
        Renderer renderer = item.GetComponent<Renderer>();
        if (renderer != null) renderer.sharedMaterial = material;
        if (!keepCollider)
        {
            Collider itemCollider = item.GetComponent<Collider>();
            if (itemCollider != null) Destroy(itemCollider);
        }
        return item;
    }

    private void VisualPart(string objectName, PrimitiveType type, Transform parent,
        Vector3 localPosition, Vector3 localScale, Material material,
        Quaternion localRotation = default)
    {
        GameObject part = CreatePrimitive(objectName, type, parent.position + localPosition,
            localScale, material, false);
        part.transform.SetParent(parent, true);
        part.transform.localPosition = localPosition;
        part.transform.localRotation = localRotation;
    }
}
