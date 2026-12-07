using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class GlowUp : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public Image glowImg;

    public void OnPointerEnter(PointerEventData eventData)
    {
        glowImg.color = Color.white;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        glowImg.color = Color.gray;
    }

}
