using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.Tilemaps;

[RequireComponent(typeof(Camera))]
public class BoardTouchCamera : MonoBehaviour
{
    private Camera boardCamera;
    private Func<bool> canMove;
    private Rect board;
    private float maxZoom;
    private Vector2Int fittedScreenSize;
    private TouchControl firstFinger;
    private TouchControl secondFinger;
    private int firstId;
    private int secondId;
    private bool canDrag;
    private Vector2 previousCenter;
    private float previousDistance;

    public static void Attach(Camera camera, Tilemap tiles, Vector2Int size, Func<bool> canMove)
    {
        if (camera == null || tiles == null || !camera.orthographic || (!Application.isMobilePlatform && Touchscreen.current == null))
            return;

        BoardTouchCamera controls = camera.GetComponent<BoardTouchCamera>();
        if (controls == null)
            controls = camera.gameObject.AddComponent<BoardTouchCamera>();

        Vector3 min = tiles.CellToWorld(Vector3Int.zero);
        Vector3 max = tiles.CellToWorld(new Vector3Int(size.x, size.y, 0));
        controls.board = Rect.MinMaxRect(min.x, min.y, max.x, max.y);
        controls.canMove = canMove;
        controls.boardCamera = camera;
        if (Application.isMobilePlatform)
            controls.FitBoard();
        controls.maxZoom = Mathf.Max(10f, camera.orthographicSize * 1.15f);
    }

    private void FitBoard()
    {
        fittedScreenSize = new Vector2Int(Screen.width, Screen.height);
        Rect safe = Screen.safeArea;
        float safeWidth = safe.width > 0 ? safe.width : Screen.width;
        float safeHeight = safe.height > 0 ? safe.height : Screen.height;
        float pixelsPerUnit = Mathf.Min(safeWidth * 0.78f / (board.width + 0.8f),
            safeHeight * 0.80f / (board.height + 0.8f));
        boardCamera.orthographicSize = Screen.height / (2f * Mathf.Max(pixelsPerUnit, 1f));
        Vector3 position = boardCamera.transform.position;
        position.x = board.center.x + boardCamera.orthographicSize * boardCamera.aspect * 0.10f;
        position.y = board.center.y;
        boardCamera.transform.position = position;
    }

    private void Update()
    {
        if (Application.isMobilePlatform && canMove != null &&
            fittedScreenSize != new Vector2Int(Screen.width, Screen.height))
        {
            FitBoard();
            maxZoom = Mathf.Max(10f, boardCamera.orthographicSize * 1.15f);
            firstFinger = null;
            secondFinger = null;
        }

        if (canMove == null || !canMove() || BoardPointer.ReadTouches(out TouchControl first, out TouchControl second) != 2)
        {
            firstFinger = null;
            secondFinger = null;
            return;
        }

        Vector2 a = first.position.ReadValue();
        Vector2 b = second.position.ReadValue();
        Vector2 center = (a + b) * 0.5f;
        float distance = Mathf.Max(1f, Vector2.Distance(a, b));
        int newFirstId = first.touchId.ReadValue();
        int newSecondId = second.touchId.ReadValue();

        if (first != firstFinger || second != secondFinger || newFirstId != firstId || newSecondId != secondId)
        {
            firstFinger = first;
            secondFinger = second;
            firstId = newFirstId;
            secondId = newSecondId;
            canDrag = !BoardPointer.IsOverUI(a) && !BoardPointer.IsOverUI(b);
        }
        else if (canDrag)
        {
            Vector3 before = boardCamera.ScreenToWorldPoint(previousCenter);
            boardCamera.orthographicSize = Mathf.Clamp(boardCamera.orthographicSize * previousDistance / distance, 1.5f, maxZoom);
            Vector3 after = boardCamera.ScreenToWorldPoint(center);
            Vector3 position = boardCamera.transform.position + (before - after);
            position.x = Mathf.Clamp(position.x, board.xMin - 2f, board.xMax + 2f);
            position.y = Mathf.Clamp(position.y, board.yMin - 2f, board.yMax + 2f);
            boardCamera.transform.position = position;
        }

        previousCenter = center;
        previousDistance = distance;
    }
}
