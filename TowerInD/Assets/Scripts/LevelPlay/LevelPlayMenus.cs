using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public partial class LevelPlay : MonoBehaviour
{
    [Header("Settings Menu")]
    [SerializeField] private GameObject settingsOverlay;
    [SerializeField] private GameObject gameOverOverlay;
    public string mainHubScene = "MainHub";
    
    [Header("Manual Pause")]
    public TMP_Text pauseButtonText;
    private bool manualPause;
    private bool settingsPause;
    private bool gameOver;
    private bool ownsPause;
    private float timeBeforePause = 1f;

    [Header("UnitContentMenu")]
    public GameObject unitContent;

    private void EnableUnits()
    {
        // if nothing is selected, keep all enabled
        if (LevelDirectory.selected == null || LevelDirectory.selected.Count == 0) return;

        // otherwise, disable all units not in the selected list
        for (int i = unitContent.transform.childCount - 1; i >= 0; i--)
        {
            foreach (int ints in LevelDirectory.selected)
            {
                if (ints == i) 
                { 
                    unitContent.transform.GetChild(i).gameObject.SetActive(false); 
                    break; 
                }
            }
        }
    }

    private void CreateLevelMenus()
    {
        if (pauseButtonText != null) pauseButtonText.text = "Pause";
        if (settingsOverlay != null) settingsOverlay.SetActive(false);
        if (gameOverOverlay != null) gameOverOverlay.SetActive(false);
        if (unitUpgradeMenu != null) unitUpgradeMenu.SetActive(false);
        if (upgradeDescriptionPanel != null) upgradeDescriptionPanel.SetActive(false);
        if (unitPreviewPanel != null) unitPreviewPanel.SetActive(false);
        if (healthToggleLabel != null)
            healthToggleLabel.text = showEnemyHealth ? "Enemy HP: ON" : "Enemy HP: OFF";
        if (settingsOverlay == null || gameOverOverlay == null)
            Debug.LogWarning("Assign Settings Overlay and Game Over Overlay on LevelPlay.", this);
    }

    public void OpenSettings()
    {
        if (gameOver || settingsOverlay == null) return;
        StopUnitPlacement();
        settingsPause = true;
        RefreshPauseState();
        settingsOverlay.transform.SetAsLastSibling();
        settingsOverlay.SetActive(true);
    }

    public void CloseSettings()
    {
        if (settingsOverlay != null) settingsOverlay.SetActive(false);
        settingsPause = false;
        RefreshPauseState();
    }

    private void ShowGameOver()
    {
        if (gameOver) return;
        gameOver = true;
        StopUnitPlacement();
        if (settingsOverlay != null) settingsOverlay.SetActive(false);
        settingsPause = false;
        RefreshPauseState();
        if (gameOverOverlay != null)
        {
            gameOverOverlay.transform.SetAsLastSibling();
            gameOverOverlay.SetActive(true);
        }
    }

    public void ToggleManualPause()
    {
        if (gameOver) return;
        manualPause = !manualPause;
        RefreshPauseState();
    }

    private void RefreshPauseState()
    {
        bool shouldPause = manualPause || settingsPause || gameOver;
        if (shouldPause)
        {
            if (!ownsPause) { timeBeforePause = Time.timeScale; ownsPause = true; }
            Time.timeScale = 0f;
        }
        else ResumeLevel();
        if (pauseButtonText != null) pauseButtonText.text = manualPause ? "Resume" : "Pause";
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
