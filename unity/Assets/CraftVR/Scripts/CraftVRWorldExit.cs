using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Returns from the Creative Mode scene to the configured launcher scene.</summary>
public class CraftVRWorldExit : MonoBehaviour
{
    [SerializeField] private string launcherSceneName = "CraftVRHome";

    public void ReturnHome()
    {
        if (!Application.CanStreamedLevelBeLoaded(launcherSceneName))
        {
            Debug.LogError("CraftVR: Launcher scene '" + launcherSceneName +
                "' is not in Build Settings / Build Profiles.");
            return;
        }

        SceneManager.LoadScene(launcherSceneName);
    }
}
