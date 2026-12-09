using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButtonSelection : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public TextMeshProUGUI buttonIndicatorText;
    public TextMeshProUGUI buttonText;
    [SerializeField] private bool handlePointerHover;
    private Coroutine hcor;
    
    private Vector2 defPos;
    private RectTransform rect;
    private Button button;

    [Header("Button Scaling")]
    public Vector3 incScale = new Vector3(1.1f, 1.1f, 1f);
    public Vector3 defScale = new Vector3(1f, 1f, 1f);

    private void Awake()
    {
        rect = (RectTransform)transform;
        button = GetComponent<Button>();
    }


    public void OnPointerEnter(PointerEventData eventData)
    {
        if (handlePointerHover && !BoardPointer.IsTouch(eventData)) Entering();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (handlePointerHover) Exiting();
    }

    public void Entering()
    {
        if (hcor != null || (button != null && !button.IsInteractable())) return;
        defPos = rect.anchoredPosition;
        buttonIndicatorText.text = "!";
        buttonIndicatorText.color = Color.yellow;

        gameObject.transform.localScale = incScale;
        hcor = StartCoroutine(Hovering());

        buttonText.color = Color.yellow;
    }
    
    public void Exiting()
    {
        if (hcor == null) return;
        buttonIndicatorText.text = "?";
        buttonIndicatorText.color = Color.white;

        StopCoroutine(hcor);
        hcor = null;
        gameObject.transform.localScale = defScale;
        rect.anchoredPosition = defPos;

        buttonText.color = Color.white;
    }

    private void OnDisable()
    {
        Exiting();
    }

    private IEnumerator Hovering()
    {
        float elapsed = 0f;
        while (true)
        {
            rect.anchoredPosition = defPos + Vector2.up * (Mathf.Sin(elapsed * 2f) * 5f);

            elapsed += Time.deltaTime;
            yield return null;
        }
    }

}
