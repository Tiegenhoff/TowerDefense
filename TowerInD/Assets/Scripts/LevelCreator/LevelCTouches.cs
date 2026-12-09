using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public partial class LevelC : MonoBehaviour
{
    public bool selection;
    public int tileSelection = -1;
    [System.NonSerialized] public TileC currentTile;

    [Header("UI")]
    public GameObject topBar;
    public GameObject endPathButtonPrefab;
    private GameObject currentEndPathButton;
    public GameObject sideBar;
    public Camera mainCamera;

    [Header("Tool Highlights")]
    public Button pathToolButton;
    public Button deleteToolButton;
    private Outline pathToolOutline;
    private Outline deleteToolOutline;
    private Coroutine runningClick;
    private readonly BoardPointer boardPointer = new BoardPointer();

    private void RefreshToolHighlights()
    {
        SetToolOutline(pathToolButton, ref pathToolOutline, nodeSelection && !deleteNodeMode);
        SetToolOutline(deleteToolButton, ref deleteToolOutline, nodeSelection && deleteNodeMode);
    }

    private void SetToolOutline(Button button, ref Outline outline, bool active)
    {
        if (button == null || button.targetGraphic == null) return;
        if (outline == null)
        {
            outline = button.targetGraphic.gameObject.AddComponent<Outline>();
            outline.effectColor = new Color(1f, 0.85f, 0.05f, 1f);
            outline.effectDistance = new Vector2(4f, -4f);
        }
        outline.enabled = active;
    }

    // normal terrain painting still uses individual tiles
    public IEnumerator ClickTile()
    {
        // ignore the click that selected the button
        yield return null;
        while (selection)
        {
            if (mapReady && boardPointer.TryTap(out Vector2 position) &&
                TryGetCell(position, out Vector3Int gridPosition))
            {
                if (groundMap[gridPosition.x, gridPosition.y].type != (int)TileType.PATH)
                {
                    TileC placedTile = new TileC();
                    placedTile.type = currentTile.type;
                    placedTile.placeable = currentTile.placeable;
                    placedTile.position = groundTilemap.GetCellCenterWorld(gridPosition);
                    placedTile.next2 = new List<TileC>();
                    groundMap[gridPosition.x, gridPosition.y] = placedTile;
                    groundTilemap.SetTile(gridPosition, tiles[placedTile.type]);
                }
            }
            yield return null;
        }
    }

    public void SelectTile(int i)
    {
        // old path buttons can use the new tool too
        if (i == (int)TileType.PATH)
        {
            SelectNodePath();
            return;
        }
        bool deselect = selection && i == tileSelection;
        StopPlacement();
        if (deselect || !mapReady || i < 0 || i >= tiles.Count)
            return;

        currentTile = new TileC();
        currentTile.type = i;
        currentTile.placeable = i == (int)TileType.GRASS;
        tileSelection = i;
        selection = true;
        runningClick = StartCoroutine(ClickTile());
    }

    private void StopPlacement()
    {
        selection = false;
        nodeSelection = false;
        tileSelection = -1;
        if (runningClick != null)
            StopCoroutine(runningClick);
        runningClick = null;
        if (defensePlacement != null)
            StopCoroutine(defensePlacement);
        defensePlacement = null;
        boardPointer.Reset();
        CancelNodeDrag();
        HideNodePaths();
        RefreshToolHighlights();
    }

    private bool TryGetCell(Vector2 screenPosition, out Vector3Int cell)
    {
        cell = Vector3Int.zero;
        if (!mapReady || groundTilemap == null)
            return false;
        Camera camera = mainCamera != null ? mainCamera : Camera.main;
        if (camera == null)
            return false;
        Ray ray = camera.ScreenPointToRay(screenPosition);
        Plane plane = new Plane(groundTilemap.transform.forward, groundTilemap.GetCellCenterWorld(Vector3Int.zero));
        float distance;
        if (!plane.Raycast(ray, out distance))
            return false;
        cell = groundTilemap.WorldToCell(ray.GetPoint(distance));
        cell.z = 0;
        return CellInsideMap(cell);
    }

    public void EndConfirmation()
    {
        if (!GenerateNodeRoutes())
            return;
        StopPlacement();
        sideBar.SetActive(false);
        if (currentEndPathButton != null)
        {
            Destroy(currentEndPathButton);
            currentEndPathButton = null;
        }
        SetupWaveControl();
    }

    // keep the original public method for other scripts
    public void GenerateRoutes()
    {
        GenerateNodeRoutes();
    }
}
