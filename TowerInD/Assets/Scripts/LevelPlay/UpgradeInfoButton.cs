using UnityEngine;
using UnityEngine.EventSystems;

// The small info button shows the tooltip without purchasing the upgrade.
public class UpgradeInfoButton : MonoBehaviour, IPointerClickHandler, IPointerDownHandler, IPointerUpHandler
{
    public LevelPlay level;
    public int slot;
    public bool isPath;
    public void OnPointerDown(PointerEventData eventData) { eventData.Use(); }
    public void OnPointerUp(PointerEventData eventData) { eventData.Use(); }
    public void OnPointerClick(PointerEventData eventData)
    {
        if (level != null) level.PinUpgradeDescription(slot, isPath);
    }
}
