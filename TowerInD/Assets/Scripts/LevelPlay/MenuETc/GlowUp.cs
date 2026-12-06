using UnityEngine;
using UnityEngine.UI;

public class GlowUp : MonoBehaviour
{
    public Image glowImg;

    public void Entering()
    {
        glowImg.color = Color.white;
    }

    public void Exiting()
    {
        glowImg.color = Color.gray;
    }

}
