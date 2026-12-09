using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StoryLevelSelect : MonoBehaviour
{
    [SerializeField] private GameObject missionSelect;
    [SerializeField] private ScrollRect mapScroll;
    [SerializeField] private GameObject stageDetails;
    [SerializeField] private Button[] stageButtons;
    [SerializeField] private TMP_Text[] stageLabels;
    [SerializeField] private TMP_Text missionTitle;
    [SerializeField] private TMP_Text stageSummary;
    [SerializeField] private TMP_Text startingWood;
    [SerializeField] private TMP_Text startingBrick;
    [SerializeField] private TMP_Text startingSteel;
    [SerializeField] private TMP_Text selectionCount;
    [SerializeField] private TMP_Text unitDescription;
    [SerializeField] private StoryUnitButton[] units;
    [SerializeField] private Button goButton;
    [SerializeField] private CanvasGroup goButtonVisuals;
    [SerializeField, Min(1)] private int maxUnits = 5;

    private readonly HashSet<StoryUnitButton> selectedUnits = new HashSet<StoryUnitButton>();
    private TextAsset[] maps;
    private TextAsset activeMap;
    private StoryUnitButton hoveredUnit;
    private StoryUnitButton clickedUnit;
    private string[] defaultLabels;
    private CanvasGroup[] stageVisuals;
    private int currentIsland;
    private int currentStage;

    private void Awake()
    {
        stageVisuals = new CanvasGroup[stageButtons.Length];
        defaultLabels = new string[stageLabels.Length];
        for (int i = 0; i < stageButtons.Length; i++)
        {
            int stageIndex = i;
            stageVisuals[i] = stageButtons[i].gameObject.AddComponent<CanvasGroup>();
            defaultLabels[i] = stageLabels[i].text.Trim();
            stageButtons[i].onClick.AddListener(() => ChooseStage(stageIndex));
        }
        CloseMission();
    }

    public void OpenMission(int island, TextAsset[] stageMaps)
    {
        if (missionSelect.activeSelf || !StoryProgress.IsIslandUnlocked(island))
            return;

        currentIsland = island;
        maps = stageMaps;
        mapScroll.StopMovement();
        mapScroll.enabled = false;
        ResetStage();
        missionSelect.SetActive(true);
    }

    public void CloseMission()
    {
        maps = null;
        ResetStage();
        missionSelect.SetActive(false);
        mapScroll.enabled = true;
    }

    private void ChooseStage(int index)
    {
        if (maps == null)
            return;

        if (stageDetails.activeSelf)
        {
            ResetStage();
            return;
        }

        if (!CanSelectStage(index))
            return;

        TextAsset map = maps[index];
        LevelData level = LevelData.Read(map.text);
        if (level == null)
        {
            Debug.LogWarning($"Could not open Island {currentIsland}, Stage {index + 1}.", this);
            return;
        }

        activeMap = map;
        currentStage = index + 1;
        stageButtons[0].interactable = true;
        stageVisuals[0].alpha = 1f;
        stageLabels[0].text = defaultLabels[index];
        for (int i = 1; i < stageButtons.Length; i++)
            stageButtons[i].gameObject.SetActive(false);

        string title = string.IsNullOrWhiteSpace(level.levelName) ? map.name : level.levelName;
        stageSummary.text = $"<b>{title}</b>\n{level.waveSave.Count} waves\n{level.size.x} × {level.size.y} tiles" +
            $"\n{level.GetStartingLives()} starting lives";

        StartingMaterials materials = level.startingMaterials ?? new StartingMaterials();
        startingWood.text = Mathf.Max(0, materials.wood).ToString();
        startingBrick.text = Mathf.Max(0, materials.brick).ToString();
        startingSteel.text = Mathf.Max(0, materials.steel).ToString();
        stageDetails.SetActive(true);
    }

    private void ResetStage()
    {
        stageDetails.SetActive(false);
        activeMap = null;
        currentStage = 0;
        missionTitle.text = $"Mission: {currentIsland}";
        hoveredUnit = null;
        clickedUnit = null;
        unitDescription.transform.parent.gameObject.SetActive(false);

        for (int i = 0; i < stageButtons.Length; i++)
        {
            stageButtons[i].gameObject.SetActive(true);
            bool unlocked = CanSelectStage(i);
            stageButtons[i].interactable = unlocked;
            stageVisuals[i].alpha = unlocked ? 1f : 0.45f;
            stageButtons[i].GetComponent<ButtonSelection>().buttonIndicatorText.text = unlocked ? "?" : "×";
            stageLabels[i].text = defaultLabels[i];
        }

        selectedUnits.Clear();
        foreach (StoryUnitButton unit in units)
            unit.SetSelected(false);
        RefreshSelection();
    }

    private bool CanSelectStage(int index)
    {
        return maps != null && index < maps.Length && maps[index] != null
            && StoryProgress.IsStageUnlocked(currentIsland, index + 1);
    }

    public void ToggleUnit(StoryUnitButton unit)
    {
        if (activeMap == null)
            return;

        if (!selectedUnits.Remove(unit) && selectedUnits.Count < maxUnits)
            selectedUnits.Add(unit);

        unit.SetSelected(selectedUnits.Contains(unit));
        clickedUnit = unit;
        RefreshSelection();
        RefreshDescription();
    }

    public void HoverUnit(StoryUnitButton unit, bool hovered)
    {
        if (hovered)
            hoveredUnit = unit;
        else if (hoveredUnit == unit)
            hoveredUnit = null;

        RefreshDescription();
    }

    private void RefreshSelection()
    {
        selectionCount.text = $"SELECT UNITS: {selectedUnits.Count}/{maxUnits}";
        goButton.interactable = activeMap != null && selectedUnits.Count > 0;
        goButtonVisuals.alpha = goButton.interactable ? 1f : 0.55f;
    }

    private void RefreshDescription()
    {
        StoryUnitButton unit = hoveredUnit != null ? hoveredUnit : clickedUnit;
        bool visible = activeMap != null && unit != null;
        unitDescription.transform.parent.gameObject.SetActive(visible);
        if (!visible)
            return;

        GameObject prefab = unit.UnitPrefab;
        TurretUpgrade upgrade = prefab.GetComponent<TurretUpgrade>();
        unitDescription.text = $"<b>{TowerInfo.DisplayName(prefab)}</b>\n\n" +
            TowerInfo.Stats(prefab, false) +
            (upgrade != null ? $"\n\nPlacement: {upgrade.placementWoodCost} Wood" : "");
    }

    public void PlayStage()
    {
        if (activeMap == null || selectedUnits.Count == 0)
            return;

        List<GameObject> excludedUnits = new List<GameObject>();
        foreach (StoryUnitButton unit in units)
        {
            if (!selectedUnits.Contains(unit))
                excludedUnits.Add(unit.UnitPrefab);
        }

        LevelDirectory.SetStoryLevel(activeMap, excludedUnits, currentIsland, currentStage, currentStage == maps.Length);
        SceneManager.LoadScene("PlayGame");
    }
}
