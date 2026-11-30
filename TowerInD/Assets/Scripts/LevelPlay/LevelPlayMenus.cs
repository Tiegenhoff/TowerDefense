using UnityEngine;
using UnityEngine.SceneManagement;

public partial class LevelPlay : MonoBehaviour
{
    [Header("Settings Menu")]
    [SerializeField] private GameObject settingsOverlay;
    [SerializeField] private GameObject gameOverOverlay;
    [Tooltip("MainHub must be included in Build Settings / Build Profiles.")]
    public string mainHubScene = "MainHub";
    private bool gameOver;
    private bool ownsPause;
    private float timeBeforePause = 1f;

    private void CreateLevelMenus()
    {
        if (settingsOverlay != null) settingsOverlay.SetActive(false);
        if (gameOverOverlay != null) gameOverOverlay.SetActive(false);
        if (healthToggleLabel != null)
            healthToggleLabel.text = showEnemyHealth ? "Enemy HP: ON" : "Enemy HP: OFF";
        if (settingsOverlay == null || gameOverOverlay == null)
            Debug.LogWarning("Assign Settings Overlay and Game Over Overlay on LevelPlay.", this);
    }

    public void OpenSettings()
    {
        if (gameOver || settingsOverlay == null) return;
        StopUnitPlacement();
        PauseLevel();
        settingsOverlay.transform.SetAsLastSibling();
        settingsOverlay.SetActive(true);
    }

    public void CloseSettings()
    {
        if (settingsOverlay != null) settingsOverlay.SetActive(false);
        if (!gameOver) ResumeLevel();
    }

    private void ShowGameOver()
    {
        if (gameOver) return;
        gameOver = true;
        StopUnitPlacement();
        if (settingsOverlay != null) settingsOverlay.SetActive(false);
        PauseLevel();
        if (gameOverOverlay != null)
        {
            gameOverOverlay.transform.SetAsLastSibling();
            gameOverOverlay.SetActive(true);
        }
    }

    private void PauseLevel()
    {
        if (!ownsPause) { timeBeforePause = Time.timeScale; ownsPause = true; }
        Time.timeScale = 0f;
    }

    private void ResumeLevel()
    {
        if (!ownsPause) return;
        Time.timeScale = timeBeforePause;
        ownsPause = false;
    }

    public void RetryLevel()
    {
        ResumeLevel();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LeaveLevel()
    {
        if (!Application.CanStreamedLevelBeLoaded(mainHubScene))
        {
            Debug.LogError("Cannot load '" + mainHubScene + "'. Add the scene to Build Settings / Build Profiles.", this);
            return;
        }
        ResumeLevel();
        SceneManager.LoadScene(mainHubScene);
    }

    private void OnDestroy() { ResumeLevel(); }
}
