using UnityEngine;
using UnityEngine.EventSystems;

public class UnitPreviewTrigger : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler
{
    public LevelPlay level;
    public GameObject unitPrefab;
    public bool imageClick;
    public void OnPointerEnter(PointerEventData data)
    {
        // Touch events also generate pointer-enter; only actual mouse hover is a preview.
        if (!imageClick && level != null && !BoardPointer.IsTouch(data))
            level.ShowUnitPreview(unitPrefab, false);
    }
    public void OnPointerClick(PointerEventData data)
    {
        if (imageClick && level != null) level.ShowUnitPreview(unitPrefab, true);
    }
}
