using UnityEngine;

/// <summary>
/// Builds a simple placeholder Creative Mode workshop at runtime.
/// Add this component to an empty GameObject in a Unity scene.
/// This creates scenery only; an XR Origin and controller setup are still required.
/// </summary>
public class CraftVRWorkshopBuilder : MonoBehaviour
{
    [Header("Workshop size")]
    [SerializeField, Min(8f)] private float floorSize = 16f;
    [SerializeField, Min(0.1f)] private float floorThickness = 0.25f;

    [Header("Optional lighting")]
    [SerializeField] private bool createLighting = true;

    private void Start()
    {
        BuildWorkshop();
    }

    [ContextMenu("Build Workshop")]
    public void BuildWorkshop()
    {
        Transform existing = transform.Find("GeneratedWorkshop");
        if (existing != null)
            Destroy(existing.gameObject);

        GameObject rootObject = new GameObject("GeneratedWorkshop");
        rootObject.transform.SetParent(transform, false);
        Transform root = rootObject.transform;

        CreateCube(root, "Workshop Floor",
            new Vector3(0f, -floorThickness * 0.5f, 0f),
            new Vector3(floorSize, floorThickness, floorSize),
            new Color(0.25f, 0.42f, 0.24f));

        CreateCube(root, "Spawn Platform",
            new Vector3(0f, 0.03f, -4.5f),
            new Vector3(3f, 0.12f, 2f),
            new Color(0.25f, 0.55f, 0.8f));

        CreateCube(root, "Build Area Marker",
            new Vector3(0f, 0.015f, 1.5f),
            new Vector3(6f, 0.03f, 6f),
            new Color(0.75f, 0.72f, 0.35f));

        CreatePaletteStand(root, "Grass Block Stand", -4f, new Color(0.25f, 0.65f, 0.22f));
        CreatePaletteStand(root, "Stone Block Stand", -2f, new Color(0.48f, 0.5f, 0.53f));
        CreatePaletteStand(root, "Wood Block Stand", 0f, new Color(0.48f, 0.29f, 0.13f));
        CreatePaletteStand(root, "Glass Block Stand", 2f, new Color(0.45f, 0.8f, 0.9f));
        CreatePaletteStand(root, "Dirt Block Stand", 4f, new Color(0.42f, 0.25f, 0.12f));

        if (createLighting)
        {
            GameObject lightObject = new GameObject("Workshop Directional Light");
            lightObject.transform.SetParent(root, false);
            lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            Light sun = lightObject.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.intensity = 1.1f;
        }
    }

    private void CreatePaletteStand(Transform root, string label, float x, Color color)
    {
        CreateCube(root, label,
            new Vector3(x, 0.25f, 5f),
            new Vector3(1.2f, 0.5f, 1.2f),
            new Color(0.22f, 0.22f, 0.24f));

        CreateCube(root, label + " Sample",
            new Vector3(x, 1f, 5f),
            Vector3.one * 0.8f,
            color);
    }

    private GameObject CreateCube(Transform parent, string objectName,
        Vector3 localPosition, Vector3 localScale, Color color)
    {
        GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.name = objectName;
        cube.transform.SetParent(parent, false);
        cube.transform.localPosition = localPosition;
        cube.transform.localScale = localScale;

        Renderer renderer = cube.GetComponent<Renderer>();
        if (renderer != null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
                shader = Shader.Find("Standard");

            if (shader != null)
            {
                Material material = new Material(shader);
                material.color = color;
                renderer.material = material;
            }
        }

        return cube;
    }
}
