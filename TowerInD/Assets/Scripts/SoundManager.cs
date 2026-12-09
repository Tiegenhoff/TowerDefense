using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    private const string VolumeKey = "Audio.SoundEffectsVolume";
    public static float Volume => PlayerPrefs.GetFloat(VolumeKey, 1f);

    [SerializeField] private AudioClip clickClip;
    [SerializeField] private AudioClip hoverClip;
    private AudioSource audioSource;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void LoadManager()
    {
        if (Instance != null)
            return;

        GameObject prefab = Resources.Load<GameObject>("SoundManager");
        if (prefab != null)
            Instantiate(prefab);
    }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;
        audioSource.volume = Volume;
    }

    public void PlaySound(AudioClip clip, float volume = 1f, float speed = 1f)
    {
        if (clip != null)
        {
            audioSource.pitch = speed;
            audioSource.PlayOneShot(clip, volume);
        }
    }

    public void PlayButtonClick() => PlaySound(clickClip);

    public void PlayButtonHover() => PlaySound(hoverClip);

    public static void SetVolume(float value)
    {
        value = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(VolumeKey, value);
        if (Instance != null)
            Instance.audioSource.volume = value;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
