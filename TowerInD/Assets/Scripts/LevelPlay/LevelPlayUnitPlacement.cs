using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public partial class LevelPlay : MonoBehaviour
{
    //public int numberTurrets;
    [Header("TempSetupTurret")]
    private GameObject turretPrefab;

    private Vector3 turretSpawnPos;
    private bool placingTurrets = false;
    private GameObject activeTurretPrefab;
    private Button placementButton;
    private Outline placementOutline;
    private GameObject placementIndicator;
    private Coroutine placementRoutine;
    private readonly BoardPointer boardPointer = new BoardPointer();

    private bool CanUseBoard => groundMap != null && mainCamera != null && !gameOver
        && !IsLevelComplete && !settingsPause;

    private void SetPlacementHighlight(Button button, GameObject indicator = null)
    {
        if (placementOutline != null) Destroy(placementOutline);
        placementOutline = null;
        if (placementIndicator != null) placementIndicator.SetActive(false);
        placementIndicator = indicator;
        placementButton = button;
        if (placementIndicator != null)
        {
            placementIndicator.SetActive(true);
            return;
        }

        if (button == null || button.targetGraphic == null) return;
        placementOutline = button.targetGraphic.gameObject.AddComponent<Outline>();
        placementOutline.effectColor = new Color(1f, 0.85f, 0.05f, 1f);
        placementOutline.effectDistance = new Vector2(4f, -4f);
    }

    private void StopUnitPlacement()
    {
        placingTurrets = false;
        boardPointer.Reset();
        activeTurretPrefab = null;
        if (placementRoutine != null) StopCoroutine(placementRoutine);
        placementRoutine = null;
        SetPlacementHighlight(null);
    }

    // for checking if a turret is already there
    private bool[,] unitPlacement;

    public void StartPlaceTurrets(GameObject turretPrefab)
    {
        StartPlaceTurrets(turretPrefab, null);
    }

    public void StartPlaceTurrets(GameObject turretPrefab, GameObject indicator)
    {
        if (!CanUseBoard || turretPrefab == null) return;
        Button clicked = EventSystem.current != null && EventSystem.current.currentSelectedGameObject != null
            ? EventSystem.current.currentSelectedGameObject.GetComponentInParent<Button>() : null;
        bool sameCard = indicator != null ? indicator == placementIndicator : clicked == null || clicked == placementButton;
        bool cancel = placingTurrets && activeTurretPrefab == turretPrefab && sameCard;
        
        StopUnitPlacement();
        
        if (cancel) return;
        if (unitPlacement == null)
            unitPlacement = new bool[groundMap.GetLength(0), groundMap.GetLength(1)];
        
        CloseUnitMenu();
        CloseUnitPreview();
        placingTurrets = true;
        activeTurretPrefab = turretPrefab;
        SetPlacementHighlight(clicked, indicator);
        placementRoutine = StartCoroutine(PlaceTurrets(turretPrefab));
    }

    private IEnumerator PlaceTurrets(GameObject turretPrefab)
    {
        yield return null; // Ignore the click that chose the button.
        while (placingTurrets)
        {
            if (!CanUseBoard)
            {
                boardPointer.Reset();
                yield return null;
                continue;
            }

            if (boardPointer.TryTap(out Vector2 position))
            {
                Vector3 mousePosWorld = mainCamera.ScreenToWorldPoint(new Vector3(position.x, position.y, 0));

                mousePosWorld.z = -1;

                Vector3Int gridPosition = groundTilemap.WorldToCell(mousePosWorld);

                // position checking
                if (gridPosition.x >= groundMap.GetLength(0) || gridPosition.y >= groundMap.GetLength(1) || gridPosition.x < 0 || gridPosition.y < 0)
                {
                    Debug.Log($"[!!!] Outside of 2D Array, Skipped");
                    yield return null;
                    continue;
                }
                if (!groundMap[gridPosition.x, gridPosition.y].placeable || unitPlacement[gridPosition.x, gridPosition.y])
                {
                    Debug.Log($"Not Valid Placement");
                    yield return null;
                    continue;
                }

                TurretUpgrade upgradePrefab = turretPrefab.GetComponent<TurretUpgrade>();
                int placementCost = upgradePrefab != null ? upgradePrefab.placementWoodCost : 0;
                if (!TrySpendMaterial("Wood", placementCost))
                {
                    Debug.Log("Not enough wood to place this turret.");
                    yield return null;
                    continue;
                }

                // set spot taken
                unitPlacement[gridPosition.x, gridPosition.y] = true;

                // convert gridPosition backt to work for precise middle tile placement
                Vector3 worldPos = groundTilemap.GetCellCenterWorld(gridPosition);
                worldPos.z = -1; // so it appears above

                // If mouse position is legal, place turret on mouse pos
                turretSpawnPos = worldPos;
                GameObject placed = Instantiate(turretPrefab, turretSpawnPos, Quaternion.identity);
                RegisterPlacedUnit(placed, gridPosition);
                TurretUpgrade placedUpgrade = placed.GetComponent<TurretUpgrade>();
                if (placedUpgrade != null) placedUpgrade.RecordPlacementCost(placementCost);
                //numberTurrets--;
                Debug.Log($"Turret placed");

                // endplacement
                startedPlacement = true; // calls to start the waves
                placementRoutine = null;
                StopUnitPlacement();
            }

            yield return null;
        }
    }
}
