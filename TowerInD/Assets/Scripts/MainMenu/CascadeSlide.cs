using System.Collections;
using UnityEngine;

public class CascadeSlide : MonoBehaviour
{
    [SerializeField] private RectTransform parentPanel;
    [SerializeField] private RectTransform childPanel;

    [SerializeField] private Vector2 parentMove = new Vector2(16f, -10f);
    [SerializeField] private Vector2 childMove = new Vector2(20f, -14f);
    [SerializeField, Min(0.01f)] private float duration = 0.35f;
    [SerializeField, Min(0f)] private float childDelay = 0.12f;

    private Vector2 parentDefault;
    private Vector2 childDefault;

    private void Awake()
    {
        parentDefault = parentPanel.anchoredPosition;
        childDefault = childPanel.anchoredPosition;
    }

    public void ShowAndSlide()
    {
        StopAllCoroutines();
        SetSlidePosition(0f);

        parentPanel.gameObject.SetActive(true);
        childPanel.gameObject.SetActive(true);

        StartCoroutine(Slide());
    }

    public void ResetAndHide()
    {
        StopAllCoroutines();

        parentPanel.anchoredPosition = parentDefault;
        childPanel.anchoredPosition = childDefault;

        childPanel.gameObject.SetActive(false);
        parentPanel.gameObject.SetActive(false);
    }

    private IEnumerator Slide()
    {
        float endTime = duration + childDelay;

        for (float elapsed = 0f; elapsed < endTime; elapsed += Time.unscaledDeltaTime)
        {
            SetSlidePosition(elapsed);
            yield return null;
        }

        SetSlidePosition(endTime);
    }

    private void SetSlidePosition(float elapsed)
    {
        float parentT = Mathf.SmoothStep(0f, 1f, elapsed / duration);
        float childT = Mathf.SmoothStep(0f, 1f, (elapsed - childDelay) / duration);

        Vector2 parentOffset = parentMove * parentT;
        parentPanel.anchoredPosition = parentDefault + parentOffset;

        // Convert the remaining motion into the child's local UI coordinates.
        Vector3 correction = childMove * childT - parentOffset;
        if (parentPanel.parent != null)
            correction = parentPanel.parent.TransformVector(correction);

        childPanel.anchoredPosition =
            childDefault + (Vector2)parentPanel.InverseTransformVector(correction);
    }
}