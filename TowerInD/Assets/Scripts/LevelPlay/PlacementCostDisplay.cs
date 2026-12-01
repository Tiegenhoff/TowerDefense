using TMPro;
using UnityEngine;

// Shows the same placement cost that LevelPlay charges for this prefab.
public class PlacementCostDisplay : MonoBehaviour
{
    public GameObject unitPrefab;
    public TMP_Text costLabel;
    private void OnEnable() { Refresh(); }
    public void Refresh()
    {
        if (costLabel == null || unitPrefab == null) return;
        TurretUpgrade unit = unitPrefab.GetComponent<TurretUpgrade>();
        int cost = unit != null ? Mathf.Max(0, unit.placementWoodCost) : 0;
        costLabel.enableAutoSizing = true;
        costLabel.fontSizeMin = 10;
        costLabel.fontSizeMax = 20;
        costLabel.text = cost > 0 ? $"Buy | {cost} Wood" : "Buy | Free";
    }
}
