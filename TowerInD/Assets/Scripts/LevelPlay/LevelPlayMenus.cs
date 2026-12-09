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
        if (LevelDirectory.ExcludedUnits == null)
            return;

        foreach (TurretShopCard card in unitContent.GetComponentsInChildren<TurretShopCard>(true))
        {
            if (LevelDirectory.ExcludedUnits.Contains(card.UnitPrefab))
                card.gameObject.SetActive(false);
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
            Debug.LogWarning("Assign Settings, Overlay not problem", this);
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

    public void ContinueAfterVictory()
    {
        LoadMenuScene(LevelDirectory.IsStoryLevel ? "LevelSelect" : mainHubScene);
    }

    public void LeaveLevel()
    {
        LoadMenuScene(mainHubScene);
    }

    private void LoadMenuScene(string sceneName)
    {
        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError($"Cannot load '{sceneName}'. Add the scene to Build Settings / Build Profiles.", this);
            return;
        }

        ResumeLevel();
        SceneManager.LoadScene(sceneName);
    }

    private void OnDestroy() { ResumeLevel(); }
}
