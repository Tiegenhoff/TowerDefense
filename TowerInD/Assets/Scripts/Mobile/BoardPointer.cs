using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

internal sealed class BoardPointer
{
    private static readonly List<RaycastResult> hits = new List<RaycastResult>();
    private TouchControl pendingTouch;
    private int touchId;
    private Vector2 startPosition;

    public static float TouchSlop => Mathf.Clamp(Mathf.Min(Screen.width, Screen.height) * 0.015f, 10f, 36f);

    public static int ReadTouches(out TouchControl first, out TouchControl second)
    {
        first = null;
        second = null;
        Touchscreen screen = Touchscreen.current;
        if (screen == null)
            return 0;

        int count = 0;
        foreach (TouchControl touch in screen.touches)
        {
            if (!touch.press.isPressed)
                continue;

            if (count == 0)
                first = touch;
            else if (count == 1)
                second = touch;

            count++;
        }
        return count;
    }

    public static bool IsTouch(PointerEventData eventData)
    {
        return eventData is ExtendedPointerEventData pointer && pointer.device is Touchscreen;
    }

    public static bool IsOverUI(Vector2 position)
    {
        if (EventSystem.current == null)
            return false;

        PointerEventData data = new PointerEventData(EventSystem.current) { position = position };
        EventSystem.current.RaycastAll(data, hits);
        bool found = false;
        foreach (RaycastResult hit in hits)
        {
            if (hit.module is GraphicRaycaster)
            {
                found = true;
                break;
            }
        }

        hits.Clear();
        return found;
    }

    public void Reset()
    {
        pendingTouch = null;
    }

    public bool TryTap(out Vector2 position)
    {
        position = Vector2.zero;
        int count = ReadTouches(out TouchControl first, out _);
        if (count > 1)
        {
            Reset();
            return false;
        }

        if (pendingTouch != null)
        {
            TouchControl touch = pendingTouch;
            position = touch.position.ReadValue();
            bool cancelled = (count == 1 && first != touch) || touch.touchId.ReadValue() != touchId ||
                touch.phase.ReadValue() == UnityEngine.InputSystem.TouchPhase.Canceled ||
                (position - startPosition).sqrMagnitude > TouchSlop * TouchSlop;
            if (cancelled)
                Reset();
            else if (touch.press.wasReleasedThisFrame)
            {
                Reset();
                return !IsOverUI(position);
            }
            else if (!touch.press.isPressed)
                Reset();

            return false;
        }

        if (count == 1)
        {
            Vector2 begin = first.position.ReadValue();
            if (first.press.wasPressedThisFrame && !IsOverUI(begin))
            {
                pendingTouch = first;
                touchId = first.touchId.ReadValue();
                startPosition = begin;
            }
            return false;
        }

        Touchscreen screen = Touchscreen.current;
        if (screen != null)
        {
            foreach (TouchControl touch in screen.touches)
            {
                if (!touch.press.wasPressedThisFrame || !touch.press.wasReleasedThisFrame ||
                    touch.phase.ReadValue() != UnityEngine.InputSystem.TouchPhase.Ended)
                    continue;

                Vector2 begin = touch.startPosition.ReadValue();
                position = touch.position.ReadValue();
                return (position - begin).sqrMagnitude <= TouchSlop * TouchSlop &&
                    !IsOverUI(begin) && !IsOverUI(position);
            }
        }

        Mouse mouse = Mouse.current;
        if (mouse == null || !mouse.leftButton.wasPressedThisFrame)
            return false;

        position = mouse.position.ReadValue();
        return !IsOverUI(position);
    }
}
