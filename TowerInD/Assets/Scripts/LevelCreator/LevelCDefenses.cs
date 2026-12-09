// Author: Brandon Birman
// Current Revision Date: 10/26/2026
// Purpose: Allows placement of a set number of turrets
// References: Most of the PlaceTurrets code is taken from LevelCTouches by Austin to track mouse position

using System.Collections;
using UnityEngine;

public partial class LevelC : MonoBehaviour
{
    public int numberTurrets;
    public GameObject turretPrefab;
    private Coroutine defensePlacement;

    public void StartPlaceTurrets()
    {
        if (!mapReady || turretPrefab == null || numberTurrets <= 0)
            return;

        StopPlacement();
        defensePlacement = StartCoroutine(PlaceTurrets());
    }

    public IEnumerator PlaceTurrets()
    {
        yield return null;
        while (numberTurrets > 0)
        {
            if (boardPointer.TryTap(out Vector2 position) && TryGetCell(position, out Vector3Int cell))
            {
                Vector3 spawn = groundTilemap.GetCellCenterWorld(cell);
                spawn.z = -1;
                Instantiate(turretPrefab, spawn, Quaternion.identity);
                numberTurrets--;
            }

            yield return null;
        }
        defensePlacement = null;
    }
}
