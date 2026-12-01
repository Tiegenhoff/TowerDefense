using UnityEngine;
using UnityEngine.EventSystems;

public class UnitPreviewExit : MonoBehaviour, IPointerExitHandler
{
    public LevelPlay level;
    public void OnPointerExit(PointerEventData data)
    {
        if (level == null) return;
        RectTransform rect = transform as RectTransform;
        Canvas canvas = GetComponentInParent<Canvas>();
        Camera camera = canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay ? canvas.worldCamera : null;
        if (rect == null || !RectTransformUtility.RectangleContainsScreenPoint(rect, data.position, camera))
            level.CloseHoverUnitPreview();
    }
}
