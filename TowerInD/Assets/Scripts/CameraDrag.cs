using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public class CameraDrag : MonoBehaviour
{
    public Camera cam;
    public GameObject camG;
    public GameObject Circle;
    public float camSpeed;

    private Coroutine pan;
    private Vector3 circleHome;

    private void Awake()
    {
        if (Circle != null)
            circleHome = Circle.transform.localPosition;
    }

    public void CameraPan()
    {
        if (pan != null || Circle == null || camG == null || !(transform is RectTransform pad))
            return;

        Canvas canvas = GetComponentInParent<Canvas>();
        Camera uiCamera = canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay
            ? canvas.worldCamera : null;
        TouchControl finger = null;
        Touchscreen screen = Touchscreen.current;
        if (screen != null)
        {
            foreach (TouchControl touch in screen.touches)
            {
                if (!touch.press.isPressed ||
                    !RectTransformUtility.RectangleContainsScreenPoint(pad, touch.position.ReadValue(), uiCamera))
                    continue;
                finger = touch;
                break;
            }
        }

        Mouse mouse = Mouse.current;
        if (finger == null && (mouse == null || !mouse.leftButton.isPressed))
            return;

        pan = StartCoroutine(MoveCamera(pad, uiCamera, finger, mouse));
    }

    private IEnumerator MoveCamera(RectTransform pad, Camera uiCamera, TouchControl finger, Mouse mouse)
    {
        int touchId = finger != null ? finger.touchId.ReadValue() : -1;
        float padRadius = Mathf.Max(1f, Mathf.Min(pad.rect.width, pad.rect.height) * 0.34f);
        while (finger != null
            ? finger.press.isPressed && finger.touchId.ReadValue() == touchId
            : mouse != null && mouse.leftButton.isPressed)
        {
            Vector2 screenPosition = finger != null ? finger.position.ReadValue() : mouse.position.ReadValue();
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(pad, screenPosition, uiCamera, out Vector2 local))
            {
                Vector2 offset = Vector2.ClampMagnitude(local - pad.rect.center, padRadius);
                Circle.transform.position = pad.TransformPoint(pad.rect.center + offset);
                camG.transform.position += (Vector3)(offset * camSpeed * Time.deltaTime);
            }

            yield return null;
        }

        Circle.transform.localPosition = circleHome;
        pan = null;
    }

    private void OnDisable()
    {
        if (pan != null)
            StopCoroutine(pan);
        pan = null;
        if (Circle != null)
            Circle.transform.localPosition = circleHome;
    }

    public void Zoom(bool zoom)
    {
        if (cam != null)
            cam.orthographicSize = Mathf.Clamp(cam.orthographicSize + (zoom ? -1 : 1), 1f, 10f);
    }

    public void Center()
    {
        if (cam != null)
            cam.transform.position = new Vector3(8.89f, 5f, -10f);
    }
}
