using TMPro;
using UnityEngine;
using UnityEngine.UI;

public partial class LevelPlay : MonoBehaviour
{
    [Header("Unit Upgrade Menu")]
    public GameObject unitUpgradeMenu;
    public TMP_Text unitUpgradeTitle;
    public TMP_Text unitUpgradeStatus;
    public TMP_Text unitStatsText;
    private float nextStatsRefresh;
    public TMP_Text upgradeFirstText, upgradeSecondText, upgradeThirdText;
    public Button[] pathButtons;
    [Tooltip("Path name and price labels in Wood, Brick, Steel order. Do not assign the info button text.")]
    public TMP_Text[] pathLabels;
    public Button[] upgradeButtons;
    public Button targetPriorityButton;
    public TMP_Text targetPriorityText;
    public void CycleTargetPriority()
    {
        if (selectedUnit == null) return;
        Targeting target = selectedUnit.GetComponent<Targeting>();
        if (target == null) target = selectedUnit.AddComponent<Targeting>();
        target.Cycle(); RefreshUpgradeMenu();
    }
    [Header("Upgrade Tooltips")]
    public GameObject upgradeDescriptionPanel;
    public TMP_Text upgradeDescriptionText;
    public TMP_Text scrapReturnText;
    [TextArea(2, 5)] public string[] pathDescriptions = {
        "Wood path: unlocks Wood upgrades and fires 25% faster.",
        "Brick path: unlocks Brick upgrades, doubles damage and reduces attack speed by 30%.",
        "Steel path: unlocks Steel upgrades and converts shots to Steel damage."
    };
    [TextArea(2, 5)] public string[] woodDescriptions = {
        "Rapid Fire Hopper: +25% attack speed per level.",
        "Multi Shot Loader: adds two non-homing side shots. Each level adds 30% of the main shot's damage to each side shot, rounded to a whole number.",
        "Splinter: each hit has +15% chance per level to damage nearby enemies for 15% of the shot's damage per level."
    };
    [TextArea(2, 5)] public string[] brickDescriptions = {
        "CounterWeight Crank: +50% damage per level; each level also reduces attack speed by 10%.",
        "Flaming Chunks: changes shots to Fire, reduces their damage and adds two random shots within a 40-degree spread per level.",
        "Extended Launch: +25% range per level."
    };
    [TextArea(2, 5)] public string[] steelDescriptions = {
        "Tempered Bolts: +30% damage and +15% base damage as true damage per level.",
        "Clockwork Spring: +35% attack speed and +10% range per level.",
        "Kinetic Accelerator: +30% range per level. The first level also gives +10% damage and lets shots pierce enemies."
    };
    private int hoveredUpgrade = -1;
    private bool hoveredPath;
    private bool pinnedUpgradeDescription;
    private Vector3Int selectedUnitCell;
    private TurretUpgrade SelectedUpgrade => selectedUnit == null ? null : selectedUnit.GetComponent<TurretUpgrade>();

    private void ShowUnitMenu(Vector3Int cell)
    {
        CloseUpgradeDescription();
        selectedUnitCell = cell;
        if (unitUpgradeMenu != null) { unitUpgradeMenu.SetActive(true); unitUpgradeMenu.transform.SetAsLastSibling(); }
        RefreshUpgradeMenu();
    }
    public void CloseUnitMenu()
    {
        CloseUpgradeDescription();
        if (unitUpgradeMenu != null) unitUpgradeMenu.SetActive(false);
        if (selectedRadius != null) Destroy(selectedRadius);
        selectedRadius = null; selectedUnit = null;
    }
    public void ChooseWoodPath() { ChooseUnitPath(UpgradePath.Wood); }
    public void ChooseBrickPath() { ChooseUnitPath(UpgradePath.Brick); }
    public void ChooseSteelPath() { ChooseUnitPath(UpgradePath.Steel); }
    private void ChooseUnitPath(UpgradePath path)
    {
        TurretUpgrade unit = SelectedUpgrade;
        bool success = unit != null && unit.ChoosePath(path, this);
        RefreshUpgradeMenu(success ? "Path selected." : "Cannot select path: check materials or existing path.");
    }
    public void UpgradeFirst() { UpgradeUnit(0); }
    public void UpgradeSecond() { UpgradeUnit(1); }
    public void UpgradeThird() { UpgradeUnit(2); }
    private void UpgradeUnit(int slot)
    {
        TurretUpgrade unit = SelectedUpgrade;
        bool success = unit != null && unit.Upgrade(slot, this);
        RefreshUpgradeMenu(success ? "Upgrade purchased." : "Choose a path, check materials and the 4-upgrade limit.");
    }
    public void ScrapSelectedUnit()
    {
        if (selectedUnit == null) return;
        TurretUpgrade upgrade = SelectedUpgrade;
        if (upgrade != null) upgrade.Refund(this);
        placedUnits.Remove(selectedUnitCell);
        if (unitPlacement != null && selectedUnitCell.x >= 0 && selectedUnitCell.y >= 0 &&
            selectedUnitCell.x < unitPlacement.GetLength(0) && selectedUnitCell.y < unitPlacement.GetLength(1))
            unitPlacement[selectedUnitCell.x, selectedUnitCell.y] = false;
        GameObject unit = selectedUnit;
        CloseUnitMenu();
        Destroy(unit);
    }
    public void ShowUpgradeDescription(int slot, bool isPath)
    {
        if (pinnedUpgradeDescription) return;
        hoveredUpgrade = slot;
        hoveredPath = isPath;
        UpdateUpgradeDescription();
    }
    public void PinUpgradeDescription(int slot, bool isPath)
    {
        pinnedUpgradeDescription = true;
        hoveredUpgrade = slot; hoveredPath = isPath;
        UpdateUpgradeDescription();
    }
    public void HideUpgradeDescription()
    {
        if (!pinnedUpgradeDescription) CloseUpgradeDescription();
    }
    public void CloseUpgradeDescription()
    {
        pinnedUpgradeDescription = false;
        hoveredUpgrade = -1;
        if (upgradeDescriptionPanel != null) upgradeDescriptionPanel.SetActive(false);
    }
    private void UpdateUpgradeDescription()
    {
        TurretUpgrade u = SelectedUpgrade;
        if (u == null || hoveredUpgrade < 0 || hoveredUpgrade > 2 || upgradeDescriptionPanel == null || upgradeDescriptionText == null)
        {
            if (upgradeDescriptionPanel != null) upgradeDescriptionPanel.SetActive(false);
            return;
        }
        string description = hoveredPath ? TowerUpgradeCatalog.PathDescription(u.kind, hoveredUpgrade) : TowerUpgradeCatalog.Description(u.kind, u.path, hoveredUpgrade);
        string cost = hoveredPath ? $"Cost: {u.pathCost} {new[] { "Wood", "Brick", "Steel" }[hoveredUpgrade]}" :
            u.path == UpgradePath.None ? "" : $"Cost: {u.upgradeCost} {u.PathMaterial}";
        string heading = hoveredPath ? new[] { "Wood Path", "Brick Path", "Steel Path" }[hoveredUpgrade] :
            u.path == UpgradePath.None ? "Upgrade" : TowerUpgradeCatalog.Name(u.kind, u.path, hoveredUpgrade);
        int level = hoveredUpgrade == 0 ? u.firstLevel : hoveredUpgrade == 1 ? u.secondLevel : u.thirdLevel;
        string levelText = !hoveredPath && u.path != UpgradePath.None ? " | LVL " + level : "";
        upgradeDescriptionText.text = "<size=25><color=#F4CE83><b>" + heading + levelText + "</b></color></size>\n\n" + description +
            (string.IsNullOrEmpty(cost) ? "" : "\n\n<b>" + cost + "</b>");
        upgradeDescriptionPanel.SetActive(true);
    }
    private void RefreshUpgradeMenu(string message = "")
    {
        if (unitUpgradeTitle != null) unitUpgradeTitle.text = TowerInfo.DisplayName(selectedUnit);
        UpdateUnitStats();
        TurretUpgrade u = SelectedUpgrade;
        if (unitUpgradeStatus != null) unitUpgradeStatus.text = u == null ? "No upgrades for this unit yet." :
            $"{u.path} | {u.TotalLevels}/4 upgrades\n{message}";
        string[] materialNames = { "Wood", "Brick", "Steel" };
        for (int i = 0; pathButtons != null && i < pathButtons.Length; i++)
        {
            Button b = pathButtons[i];
            if (b == null) continue;
            b.interactable = u != null && u.kind != TowerKind.Area && u.path == UpgradePath.None;
            TMP_Text label = pathLabels != null && i < pathLabels.Length ? pathLabels[i] : null;
            if (label != null && i < materialNames.Length)
            {
                label.enableAutoSizing = true; label.fontSizeMin = 11; label.fontSizeMax = 20;
                label.text = materialNames[i] + " Path" + (u != null ? $"\n{u.pathCost} {materialNames[i]}" : "");
            }
        }
        foreach (Button b in upgradeButtons) if (b != null) b.interactable = u != null && u.path != UpgradePath.None && u.TotalLevels < 4;
        string[] names = { "Upgrade 1", "Upgrade 2", "Upgrade 3" };
        if (u != null && u.path != UpgradePath.None)
            for (int i = 0; i < 3; i++) names[i] = TowerUpgradeCatalog.Name(u.kind, u.path, i);
        bool choosesTarget = selectedUnit != null && (selectedUnit.GetComponent<BulletScript>() != null || selectedUnit.GetComponent<LineAttackTurret>() != null);
        if (targetPriorityButton != null) targetPriorityButton.interactable = choosesTarget;
        if (targetPriorityText != null)
        {
            Targeting target = choosesTarget ? selectedUnit.GetComponent<Targeting>() : null;
            if (choosesTarget && target == null) target = selectedUnit.AddComponent<Targeting>();
            targetPriorityText.text = choosesTarget ? "Target: " + target.priority : "Targets all in range";
        }
        SetUpgradeLabel(upgradeFirstText, names[0], u != null ? u.firstLevel : 0, u);
        SetUpgradeLabel(upgradeSecondText, names[1], u != null ? u.secondLevel : 0, u);
        SetUpgradeLabel(upgradeThirdText, names[2], u != null ? u.thirdLevel : 0, u);
        if (scrapReturnText != null)
        {
            scrapReturnText.enableAutoSizing = true;
            scrapReturnText.fontSizeMin = 10;
            scrapReturnText.fontSizeMax = 20;
            string refund = "";
            if (u != null)
            {
                if (u.WoodRefund > 0) refund += $"{u.WoodRefund} Wood ";
                if (u.BrickRefund > 0) refund += $"{u.BrickRefund} Brick ";
                if (u.SteelRefund > 0) refund += $"{u.SteelRefund} Steel ";
            }
            scrapReturnText.text = "Scrap | Return\n" + (refund.Length == 0 ? "None" : refund.TrimEnd());
        }
        if (hoveredUpgrade >= 0) UpdateUpgradeDescription();
    }
    private void UpdateUnitStats()
    {
        if (unitStatsText != null) unitStatsText.text = TowerInfo.Stats(selectedUnit, true);
    }
    private void TickUnitStats()
    {
        if (selectedUnit != null && Time.unscaledTime >= nextStatsRefresh)
        {
            nextStatsRefresh = Time.unscaledTime + .25f;
            UpdateUnitStats();
        }
    }
    private static void SetUpgradeLabel(TMP_Text label, string name, int level, TurretUpgrade u)
    {
        if (label == null) return;
        label.enableAutoSizing = true; label.fontSizeMin = 12; label.fontSizeMax = 22;
        label.text = name + " | LVL " + level + (u != null && u.path != UpgradePath.None ? $"\nCost: {u.upgradeCost} {u.PathMaterial}" : "");
    }
}
