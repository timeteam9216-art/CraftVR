using UnityEngine;

/// <summary>
/// Reports missing essentials when the Creative Mode scene starts.
/// This does not configure OpenXR or create a headset rig automatically.
/// </summary>
public class CraftVRWorldSceneValidator : MonoBehaviour
{
    [SerializeField] private CraftVRWorkshopBuilder workshopBuilder;
    [SerializeField] private CraftVRWorldBootstrap worldBootstrap;
    [SerializeField] private CraftVRPlayerMovement playerMovement;
    [SerializeField] private CraftVRBlockBuilder blockBuilder;
    [SerializeField] private CraftVRWorldSaveSystem saveSystem;

    private void Start()
    {
        Check(workshopBuilder, "Workshop Builder");
        Check(worldBootstrap, "World Bootstrap");
        Check(playerMovement, "XR Player Movement");
        Check(blockBuilder, "Block Builder");
        Check(saveSystem, "World Save System");
        Debug.Log("CraftVR: Scene reference check complete. Verify XR runtime and controller bindings on Quest.");
    }

    private void Check(Object reference, string label)
    {
        if (reference == null)
            Debug.LogError("CraftVR: Missing " + label + " reference in scene validator.");
    }
}
