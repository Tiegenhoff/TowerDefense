using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class UIButtonAudio : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    private readonly HashSet<int> hoveringPointers = new HashSet<int>();
    private Button button;

    private void Awake()
    {
        button = GetComponent<Button>();
    }

    private void OnEnable()
    {
        if (button != null)
            button.onClick.AddListener(PlayClick);
    }

    private void OnDisable()
    {
        if (button != null)
            button.onClick.RemoveListener(PlayClick);
        hoveringPointers.Clear();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!IsTouch(eventData) && HoverTarget(eventData) == this)
            BeginHover(eventData.pointerId);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        hoveringPointers.Remove(eventData.pointerId);
        if (IsTouch(eventData))
            return;

        // Moving off a nested button can expose a parent without a new enter event.
        UIButtonAudio next = HoverTarget(eventData);
        if (next != null && next != this && transform.IsChildOf(next.transform))
            next.BeginHover(eventData.pointerId);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        // Image-based buttons handle their own pointer click. Regular buttons use onClick.
        if (button == null && eventData.button == PointerEventData.InputButton.Left)
            PlayClick();
    }

    private void BeginHover(int pointerId)
    {
        if (isActiveAndEnabled && (button == null || (button.isActiveAndEnabled && button.IsInteractable())) &&
            hoveringPointers.Add(pointerId) && SoundManager.Instance != null)
            SoundManager.Instance.PlayButtonHover();
    }

    private static void PlayClick()
    {
        if (SoundManager.Instance != null)
            SoundManager.Instance.PlayButtonClick();
    }

    private static bool IsTouch(PointerEventData eventData)
    {
        return eventData is ExtendedPointerEventData data && data.device is Touchscreen;
    }

    private static UIButtonAudio HoverTarget(PointerEventData eventData)
    {
        GameObject hit = eventData.pointerCurrentRaycast.gameObject;
        return hit != null ? hit.GetComponentInParent<UIButtonAudio>() : null;
    }
}
