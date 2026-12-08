using UnityEngine;
using UnityEngine.EventSystems;

public class StoryUnitButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
{
    [SerializeField] private StoryLevelSelect levelSelect;
    [SerializeField] private GameObject unitPrefab;
    [SerializeField] private GameObject selected;
    [SerializeField] private GameObject notSelected;

    public GameObject UnitPrefab => unitPrefab;

    public void Toggle()
    {
        levelSelect.ToggleUnit(this);
    }

    public void SetSelected(bool value)
    {
        selected.SetActive(value);
        notSelected.SetActive(!value);
    }

    public void OnPointerEnter(PointerEventData eventData) => levelSelect.HoverUnit(this, true);
    public void OnPointerExit(PointerEventData eventData) => levelSelect.HoverUnit(this, false);
    public void OnSelect(BaseEventData eventData) => levelSelect.HoverUnit(this, true);
    public void OnDeselect(BaseEventData eventData) => levelSelect.HoverUnit(this, false);
}
