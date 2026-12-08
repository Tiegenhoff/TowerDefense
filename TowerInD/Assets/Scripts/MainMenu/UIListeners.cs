using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIListeners : MonoBehaviour
{
    public Toggle SetFullscreen;
    public TMP_Dropdown SetResolution;
    private Resolution nativeRes;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        nativeRes = Screen.currentResolution;
        SetFullscreen.onValueChanged.AddListener(FullScreenChanged);
        SetResolution.onValueChanged.AddListener(ResolutionChanged);
    }

    public void FullScreenChanged(bool value)
    {
        switch (value)
        {
            case false:
                Screen.fullScreen = false;
                break;
            case true:
                Screen.fullScreen = true;
                break;
        }
    }

    public void ResolutionChanged(int value)
    {
        bool isFullScreen = Screen.fullScreen;
        int width = nativeRes.width;
        int height = nativeRes.height;

        switch (value)
        {
            case 0:
                // Native resolution
                Screen.SetResolution(width, height, isFullScreen);
                break;
            case 1:
                Screen.SetResolution(3840, 2160, isFullScreen);
                break;
            case 2:
                Screen.SetResolution(2560, 1440, isFullScreen);
                break;
            case 3:
                Screen.SetResolution(1920, 1080, isFullScreen);
                break;
            case 4:
                Screen.SetResolution(1280, 720, isFullScreen);
                break;
        }
    }
}
