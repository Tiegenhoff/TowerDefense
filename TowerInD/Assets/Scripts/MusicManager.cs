using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class MusicManager : MonoBehaviour
{
    private const string VolumeKey = "Audio.MusicVolume";
    public static MusicManager Instance { get; private set; }
    public static float Volume => PlayerPrefs.GetFloat(VolumeKey, 1f);

    [SerializeField] private AudioClip startingTrack;
    private AudioSource source;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void LoadManager()
    {
        if (Instance != null)
            return;

        GameObject prefab = Resources.Load<GameObject>("MusicManager");
        if (prefab != null)
            Instantiate(prefab);
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        source = GetComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0f;
        source.loop = true;
        source.volume = Volume;
    }

    private void Start()
    {
        PlayMusic(startingTrack);
    }

    public void PlayMusic(AudioClip track)
    {
        if (source.clip == track && source.isPlaying)
            return;

        source.clip = track;
        if (track != null)
            source.Play();
        else
            source.Stop();
    }

    public static void SetVolume(float value)
    {
        value = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(VolumeKey, value);
        if (Instance != null)
            Instance.source.volume = value;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
