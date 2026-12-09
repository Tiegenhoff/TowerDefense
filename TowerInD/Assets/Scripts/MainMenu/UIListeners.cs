using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIListeners : MonoBehaviour
{
    public Toggle SetFullscreen;
    public TMP_Dropdown SetResolution;
    [SerializeField] private Slider soundEffectsVolume;
    [SerializeField] private Slider musicVolume;
    [SerializeField] private TMP_Text soundEffectsPercent;
    [SerializeField] private TMP_Text musicPercent;
    [SerializeField] private CanvasGroup mainButtons;

    private readonly List<Vector2Int> resolutions = new List<Vector2Int>();

    private void OnEnable()
    {
        mainButtons.interactable = false;
        mainButtons.blocksRaycasts = false;
        SetResolution.transform.parent.gameObject.SetActive(!Application.isMobilePlatform);
        if (!Application.isMobilePlatform)
        {
            RefreshDisplayControls();
            SetFullscreen.onValueChanged.AddListener(FullScreenChanged);
            SetResolution.onValueChanged.AddListener(ResolutionChanged);
        }

        soundEffectsVolume.SetValueWithoutNotify(SoundManager.Volume);
        musicVolume.SetValueWithoutNotify(MusicManager.Volume);
        SetPercent(soundEffectsPercent, soundEffectsVolume.value);
        SetPercent(musicPercent, musicVolume.value);
        soundEffectsVolume.onValueChanged.AddListener(SoundEffectsChanged);
        musicVolume.onValueChanged.AddListener(MusicChanged);
    }

    private void OnDisable()
    {
        SetFullscreen.onValueChanged.RemoveListener(FullScreenChanged);
        SetResolution.onValueChanged.RemoveListener(ResolutionChanged);
        soundEffectsVolume.onValueChanged.RemoveListener(SoundEffectsChanged);
        musicVolume.onValueChanged.RemoveListener(MusicChanged);
        mainButtons.interactable = true;
        mainButtons.blocksRaycasts = true;
        PlayerPrefs.Save();
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused)
            PlayerPrefs.Save();
    }

    private void RefreshDisplayControls()
    {
        Resolution monitor = Screen.currentResolution;
        int nativeWidth = Display.main.systemWidth;
        int nativeHeight = Display.main.systemHeight;
        Vector2Int native = nativeWidth > 0 && nativeHeight > 0
            ? new Vector2Int(nativeWidth, nativeHeight)
            : new Vector2Int(monitor.width, monitor.height);
        Vector2Int current = new Vector2Int(Screen.width, Screen.height);

        resolutions.Clear();
        resolutions.Add(native);
        AddResolution(new Vector2Int(3840, 2160));
        AddResolution(new Vector2Int(2560, 1440));
        AddResolution(new Vector2Int(1920, 1080));
        AddResolution(new Vector2Int(1280, 720));
        AddResolution(current);

        List<string> labels = new List<string> { "Native Resolution" };
        for (int i = 1; i < resolutions.Count; i++)
            labels.Add($"{resolutions[i].x} × {resolutions[i].y}");

        SetResolution.ClearOptions();
        SetResolution.AddOptions(labels);
        SetResolution.SetValueWithoutNotify(resolutions.IndexOf(current));
        SetResolution.RefreshShownValue();
        SetFullscreen.SetIsOnWithoutNotify(Screen.fullScreen);
    }

    private void AddResolution(Vector2Int size)
    {
        if (!resolutions.Contains(size))
            resolutions.Add(size);
    }

    public void FullScreenChanged(bool value)
    {
        Screen.fullScreen = value;
    }

    public void ResolutionChanged(int value)
    {
        if (value >= 0 && value < resolutions.Count)
        {
            Vector2Int size = resolutions[value];
            Screen.SetResolution(size.x, size.y, SetFullscreen.isOn);
        }
    }

    private void SoundEffectsChanged(float value)
    {
        SoundManager.SetVolume(value);
        SetPercent(soundEffectsPercent, value);
    }

    private void MusicChanged(float value)
    {
        MusicManager.SetVolume(value);
        SetPercent(musicPercent, value);
    }

    private static void SetPercent(TMP_Text label, float volume)
    {
        label.text = $"{Mathf.RoundToInt(volume * 100f)}%";
    }
}
