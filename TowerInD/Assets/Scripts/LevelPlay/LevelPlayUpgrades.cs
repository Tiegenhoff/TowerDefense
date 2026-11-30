using TMPro;
using UnityEngine;
using UnityEngine.UI;

public partial class LevelPlay : MonoBehaviour
{
    [Header("Unit Upgrade Menu")]
    public GameObject unitUpgradeMenu;
    public TMP_Text unitUpgradeTitle;
    public TMP_Text unitUpgradeStatus;
    public TMP_Text upgradeFirstText, upgradeSecondText, upgradeThirdText;
    public Button[] pathButtons;
    public Button[] upgradeButtons;
    [Min(0)] public int startingWood = 5;
    private Vector3Int selectedUnitCell;
    private TurretUpgrade SelectedUpgrade => selectedUnit == null ? null : selectedUnit.GetComponent<TurretUpgrade>();

    private void ShowUnitMenu(Vector3Int cell)
    {
        selectedUnitCell = cell;
        if (unitUpgradeMenu != null) { unitUpgradeMenu.SetActive(true); unitUpgradeMenu.transform.SetAsLastSibling(); }
        RefreshUpgradeMenu();
    }
    public void CloseUnitMenu()
    {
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
    private void RefreshUpgradeMenu(string message = "")
    {
        if (unitUpgradeTitle != null) unitUpgradeTitle.text = selectedUnit == null ? "Unit" : selectedUnit.name.Replace("(Clone)", "");
        TurretUpgrade u = SelectedUpgrade;
        if (unitUpgradeStatus != null) unitUpgradeStatus.text = u == null ? "No upgrades for this unit yet." :
            $"{u.path} | {u.TotalLevels}/4 upgrades | Path {u.pathCost}, upgrade {u.upgradeCost}\n{message}";
        foreach (Button b in pathButtons) if (b != null) b.interactable = u != null && u.path == UpgradePath.None;
        foreach (Button b in upgradeButtons) if (b != null) b.interactable = u != null && u.path != UpgradePath.None && u.TotalLevels < 4;
        string[] names = u == null || u.path == UpgradePath.None ? new[] { "Upgrade 1", "Upgrade 2", "Upgrade 3" } :
            u.path == UpgradePath.Wood ? new[] { "Rapid Fire Hopper", "Multi Shot Loader", "Splinter" } :
            u.path == UpgradePath.Brick ? new[] { "CounterWeight Crank", "Flaming Chunks", "Extended Launch" } :
            new[] { "Tempered Bolts", "Clockwork Spring", "Kinetic Accelerator" };
        if (upgradeFirstText != null) upgradeFirstText.text = names[0] + (u != null ? " (" + u.firstLevel + ")" : "");
        if (upgradeSecondText != null) upgradeSecondText.text = names[1] + (u != null ? " (" + u.secondLevel + ")" : "");
        if (upgradeThirdText != null) upgradeThirdText.text = names[2] + (u != null ? " (" + u.thirdLevel + ")" : "");
    }
}
