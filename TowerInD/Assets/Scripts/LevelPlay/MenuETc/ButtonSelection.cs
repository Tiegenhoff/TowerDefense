using System.Collections;
using System.Timers;
using TMPro;
using UnityEngine;

public class ButtonSelection : MonoBehaviour
{
    public TextMeshProUGUI buttonIndicatorText;
    public TextMeshProUGUI buttonText;
    private Coroutine hcor;
    
    private Vector2 defPos;
    private RectTransform rect;

    [Header("Button Scaling")]
    public Vector3 incScale = new Vector3(1.1f, 1.1f, 1f);
    public Vector3 defScale = new Vector3(1f, 1f, 1f);

    private void Awake()
    {
        rect = (RectTransform)transform;
        defPos = rect.anchoredPosition;
    }


    public void Entering()
    {
        buttonIndicatorText.text = "!";
        buttonIndicatorText.color = Color.yellow;

        gameObject.transform.localScale = incScale;
        hcor = StartCoroutine(Hovering());

        buttonText.color = Color.yellow;
    }
    
    public void Exiting()
    {
        buttonIndicatorText.text = "?";
        buttonIndicatorText.color = Color.white;

        StopCoroutine(hcor);
        gameObject.transform.localScale = defScale;
        //gameObject.transform.localPosition = defPos;
        rect.anchoredPosition = defPos;

        buttonText.color = Color.white;
    }

    /*private void Start()
    {
        defPos = gameObject.transform.localPosition;
    }*/

    private IEnumerator Hovering()
    {
        float elapsed = 0f;
        while (true)
        {
            rect.anchoredPosition = defPos + Vector2.up * (Mathf.Sin(elapsed * 2f) * 5f);

            elapsed += Time.deltaTime;
            //gameObject.transform.localPosition = new Vector3(defPos.x, defPos.y + Mathf.Sin(Time.time * 2f) * 5f, defPos.z);
            yield return null;
        }
    }

}
