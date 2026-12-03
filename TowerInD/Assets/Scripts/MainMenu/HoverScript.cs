using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
//using UnityEngine.iOS;

public class HoverScript : MonoBehaviour
{
    public TextMeshProUGUI hoverText;
    public Transform defaultPosition;

    public void Entering()
    {
        gameObject.transform.position += new Vector3(0, .25f, 0);
        hoverText.color = Color.yellow;
    }

    public void Exiting()
    {
        gameObject.transform.position = defaultPosition.transform.position;
        hoverText.color = Color.white;
    }
}
