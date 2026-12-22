using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Creates a basic world-entry menu at runtime. Attach to a Canvas in CraftVRHome
/// and assign the Enter World button, or call EnterWorld from the button OnClick.
/// </summary>
public class CraftVRHomeMenu : MonoBehaviour
{
    [SerializeField] private CraftVRWorldEntry worldEntry;

    public void EnterWorld()
    {
        if (worldEntry == null)
        {
            Debug.LogError("CraftVR: Assign CraftVRWorldEntry to the home menu.");
            return;
        }

        worldEntry.EnterWorld();
    }
}
