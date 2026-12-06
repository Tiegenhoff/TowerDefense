using UnityEngine;

public class OnAwakePlaySound : MonoBehaviour
{
    public AudioClip clip;

    private void Start()
    {
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySound(clip);
        }
    }
}
