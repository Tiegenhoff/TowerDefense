using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StoryLevelSelect : MonoBehaviour
{
    [SerializeField] private GameObject missionSelect;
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
    private string defaultTitle;

    private void Awake()
    {
        defaultTitle = missionTitle.text;
        defaultLabels = new string[stageLabels.Length];
        for (int i = 0; i < stageButtons.Length; i++)
        {
            int stageIndex = i;
            defaultLabels[i] = stageLabels[i].text.Trim();
            stageButtons[i].onClick.AddListener(() => ChooseStage(stageIndex));
        }
        CloseMission();
    }

    public void OpenMission(TextAsset[] stageMaps)
    {
        maps = stageMaps;
        ResetStage();
        missionSelect.SetActive(true);
    }

    public void CloseMission()
    {
        maps = null;
        ResetStage();
        missionSelect.SetActive(false);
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

        if (index >= maps.Length || maps[index] == null)
            return;

        TextAsset map = maps[index];
        LevelData level = LevelData.Read(map.text);
        if (level == null)
        {
            missionTitle.text = "Map unavailable";
            return;
        }

        activeMap = map;
        stageLabels[0].text = defaultLabels[index];
        missionTitle.text = defaultTitle;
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
        missionTitle.text = defaultTitle;
        hoveredUnit = null;
        clickedUnit = null;
        unitDescription.transform.parent.gameObject.SetActive(false);

        for (int i = 0; i < stageButtons.Length; i++)
        {
            stageButtons[i].gameObject.SetActive(true);
            stageButtons[i].interactable = maps != null && i < maps.Length && maps[i] != null;
            stageLabels[i].text = defaultLabels[i];
        }

        selectedUnits.Clear();
        foreach (StoryUnitButton unit in units)
            unit.SetSelected(false);
        RefreshSelection();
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

        LevelDirectory.SetStoryLevel(activeMap, excludedUnits);
        SceneManager.LoadScene("PlayGame");
    }
}
