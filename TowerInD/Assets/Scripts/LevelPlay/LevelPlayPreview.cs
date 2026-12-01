using TMPro;
using UnityEngine;
using UnityEngine.UI;

public partial class LevelPlay : MonoBehaviour
{
    [Header("Unit Sidebar Preview")]
    public GameObject unitPreviewPanel;
    public TMP_Text unitPreviewText;
    public ScrollRect unitPreviewScroll;
    private bool unitPreviewPinned;
    private GameObject lastPreview;

    public void ShowUnitPreview(GameObject prefab, bool pin)
    {
        if (prefab == null || unitPreviewPanel == null || unitPreviewText == null) return;
        // Hovering another card switches the preview. A tapped preview remains open
        // until another card is chosen or the close button is pressed.
        if (!pin && unitPreviewPinned && prefab == lastPreview) return;
        bool changed = lastPreview != prefab;
        unitPreviewPinned = pin;
        lastPreview = prefab;
        unitPreviewText.text = TowerInfo.Preview(prefab);
        unitPreviewPanel.SetActive(true);
        unitPreviewPanel.transform.SetAsLastSibling();
        if (changed && unitPreviewScroll != null)
        {
            Canvas.ForceUpdateCanvases();
            unitPreviewScroll.verticalNormalizedPosition = 1f;
        }
    }
    public void CloseHoverUnitPreview()
    {
        if (!unitPreviewPinned) CloseUnitPreview();
    }
    public void CloseUnitPreview()
    {
        unitPreviewPinned = false; lastPreview = null;
        if (unitPreviewPanel != null) unitPreviewPanel.SetActive(false);
    }
}
