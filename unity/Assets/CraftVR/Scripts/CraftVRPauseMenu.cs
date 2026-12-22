using UnityEngine;

/// <summary>
/// Simple pause/resume handler. Connect menu buttons to Pause and Resume.
/// A visible pause menu should remain active while timeScale is zero.
/// </summary>
public class CraftVRPauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel;

    public void Pause()
    {
        Time.timeScale = 0f;
        if (pausePanel != null) pausePanel.SetActive(true);
    }

    public void Resume()
    {
        Time.timeScale = 1f;
        if (pausePanel != null) pausePanel.SetActive(false);
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;
    }
}
