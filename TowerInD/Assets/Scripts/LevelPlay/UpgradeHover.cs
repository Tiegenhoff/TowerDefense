using UnityEngine;
using UnityEngine.EventSystems;

// Attach to a path or upgrade button. The tooltip remains visible while hovering,
// including when the Unity Button is non-interactable.
public class UpgradeHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public LevelPlay level;
    public int slot;
    public bool isPath;
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (level != null) level.ShowUpgradeDescription(slot, isPath);
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        if (level != null) level.HideUpgradeDescription();
    }
    private void OnDisable()
    {
        if (level != null) level.HideUpgradeDescription();
    }
}
