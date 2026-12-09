using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Canvas), typeof(CanvasScaler))]
public class MobileCanvasLayout : MonoBehaviour
{
    [SerializeField] private Vector2 referenceSize = new Vector2(1920, 1080);
    [SerializeField] private RectTransform rightSidebar;
    [SerializeField] private RectTransform topToolbar;
    [SerializeField] private RectTransform pauseButton;
    [SerializeField] private RectTransform settingsButton;
    [SerializeField] private RectTransform unitPreview;
    [SerializeField] private RectTransform upgradeMenu;

    private RectTransform safeContent;
    private CanvasScaler scaler;
    private Rect lastSafeArea;
    private Vector2Int lastScreenSize;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void SetMobileOrientation()
    {
        if (!Application.isMobilePlatform)
            return;

        Screen.autorotateToPortrait = false;
        Screen.autorotateToPortraitUpsideDown = false;
        Screen.autorotateToLandscapeLeft = true;
        Screen.autorotateToLandscapeRight = true;
        Screen.orientation = ScreenOrientation.AutoRotation;
    }

    private void Awake()
    {
        if (!Application.isMobilePlatform)
        {
            enabled = false;
            return;
        }

        Canvas canvas = GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        transform.localScale = Vector3.one;
        scaler = GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;

        Transform root = transform;
        int children = root.childCount;
        safeContent = new GameObject("Safe Area", typeof(RectTransform)).GetComponent<RectTransform>();
        safeContent.SetParent(root, false);
        for (int i = 0; i < children; i++)
            root.GetChild(0).SetParent(safeContent, false);

        Anchor(rightSidebar, new Vector2(1, 0.5f), new Vector2(-99, 0));
        Anchor(topToolbar, new Vector2(0.5f, 1), new Vector2(0, -63));
        Anchor(pauseButton, new Vector2(1, 0), new Vector2(-410, 90));
        Anchor(settingsButton, new Vector2(1, 0), new Vector2(-280, 90));
        Anchor(unitPreview, new Vector2(1, 0.5f), new Vector2(-538, 0));
        Anchor(upgradeMenu, new Vector2(1, 0.5f), new Vector2(-470, 0));
        RefreshSafeArea();
    }

    private void Update()
    {
        RefreshSafeArea();
    }

    private void RefreshSafeArea()
    {
        Vector2Int screenSize = new Vector2Int(Screen.width, Screen.height);
        Rect safeArea = Screen.safeArea;
        if (screenSize.x <= 0 || screenSize.y <= 0)
            return;

        if (safeArea.width <= 0 || safeArea.height <= 0)
            safeArea = new Rect(0, 0, screenSize.x, screenSize.y);

        if (screenSize == lastScreenSize && safeArea == lastSafeArea)
            return;

        lastScreenSize = screenSize;
        lastSafeArea = safeArea;
        scaler.scaleFactor = Mathf.Min(safeArea.width / referenceSize.x, safeArea.height / referenceSize.y);
        safeContent.anchorMin = new Vector2(safeArea.xMin / screenSize.x, safeArea.yMin / screenSize.y);
        safeContent.anchorMax = new Vector2(safeArea.xMax / screenSize.x, safeArea.yMax / screenSize.y);
        safeContent.offsetMin = Vector2.zero;
        safeContent.offsetMax = Vector2.zero;
    }

    private static void Anchor(RectTransform control, Vector2 anchor, Vector2 offset)
    {
        if (control == null)
            return;

        control.anchorMin = anchor;
        control.anchorMax = anchor;
        control.anchoredPosition = offset;
    }
}
