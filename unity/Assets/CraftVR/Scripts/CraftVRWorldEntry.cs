using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Loads the configured Creative Mode scene from a launcher/menu scene.</summary>
public class CraftVRWorldEntry : MonoBehaviour
{
    [SerializeField] private string worldSceneName = "CraftVRWorld";

    public void EnterWorld()
    {
        if (string.IsNullOrWhiteSpace(worldSceneName))
        {
            Debug.LogError("CraftVR: Set the world scene name before entering.");
            return;
        }

        if (!Application.CanStreamedLevelBeLoaded(worldSceneName))
        {
            Debug.LogError("CraftVR: World scene '" + worldSceneName +
                "' is not in Build Settings / Build Profiles. Add it before pressing Play.");
            return;
        }

        SceneManager.LoadScene(worldSceneName);
    }
}
