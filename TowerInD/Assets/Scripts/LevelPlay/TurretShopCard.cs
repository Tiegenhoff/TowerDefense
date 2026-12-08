using UnityEngine;

public class TurretShopCard : MonoBehaviour
{
    [SerializeField] private LevelPlay level;
    [SerializeField] private PlacementCostDisplay costDisplay;
    [SerializeField] private GameObject selectedIndicator;

    public GameObject UnitPrefab => costDisplay.unitPrefab;

    public void Buy()
    {
        level.StartPlaceTurrets(costDisplay.unitPrefab, selectedIndicator);
    }

    public void ShowInfo()
    {
        level.ShowUnitPreview(costDisplay.unitPrefab, true);
    }
}
