using UnityEngine;

/// <summary>
/// Validates the minimum scene references and builds the placeholder workshop.
/// Add this to an empty object in CraftVRWorld and assign the workshop builder.
/// </summary>
public class CraftVRWorldBootstrap : MonoBehaviour
{
    [SerializeField] private CraftVRWorkshopBuilder workshopBuilder;
    [SerializeField] private Transform playerRig;
    [SerializeField] private Transform spawnPoint;

    private void Start()
    {
        if (workshopBuilder == null)
            Debug.LogError("CraftVR: Assign CraftVRWorkshopBuilder in the world scene.");
        else
            workshopBuilder.BuildWorkshop();

        if (playerRig == null)
            Debug.LogError("CraftVR: Assign the XR Origin/player rig in the world scene.");

        if (spawnPoint == null)
            Debug.LogError("CraftVR: Assign a spawn point in the world scene.");
        else if (playerRig != null)
            playerRig.SetPositionAndRotation(spawnPoint.position, spawnPoint.rotation);
    }
}
