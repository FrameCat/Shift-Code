
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Lives only on the Main Camera of the bonus levels.
// Handles UI adaptation between portrait and landscape.
[DefaultExecutionOrder(100)]
public class BonusOrientation : MonoBehaviour
{
    [Header("Progress Bar (Portrait only)")]
    [Tooltip("Extra space below the top safe area for the progress bar in portrait, in Canvas reference units.")]
    public float portraitSliderPadding = 16f;

    public CanvasScaler canvasScaler;
    public RectTransform sliderRect;

    private float baseCanvasMatch = 0f;
    private Vector2 baseSliderPosition;
    private Vector2 baseSliderSize;

    private bool layoutApplied;
    private bool lastPortrait;
    private int lastScreenWidth = -1;
    private int lastScreenHeight = -1;
    private Rect lastSafeArea;

    private void Awake()
    {
        if (canvasScaler == null)
        {
            canvasScaler = FindAnyObjectByType<CanvasScaler>();
        }

        if (sliderRect == null)
        {
            Slider slider = FindAnyObjectByType<Slider>();
            if (slider != null)
            {
                sliderRect = slider.GetComponent<RectTransform>();
            }
        }

        if (canvasScaler != null)
        {
            baseCanvasMatch = canvasScaler.matchWidthOrHeight;
        }

        if (sliderRect != null)
        {
            baseSliderPosition = sliderRect.anchoredPosition;
            baseSliderSize = sliderRect.sizeDelta;
        }
    }

    private void LateUpdate()
    {
        bool portrait = Screen.height > Screen.width;

        // Only update the UI when orientation, resolution or safe area changes.
        Rect safeArea = Screen.safeArea;

        if (!layoutApplied ||
            portrait != lastPortrait ||
            Screen.width != lastScreenWidth ||
            Screen.height != lastScreenHeight ||
            safeArea != lastSafeArea)
        {
            ApplyCanvasLayout(portrait);

            layoutApplied = true;
            lastPortrait = portrait;
            lastScreenWidth = Screen.width;
            lastScreenHeight = Screen.height;
            lastSafeArea = safeArea;
        }
    }

    private void ApplyCanvasLayout(bool portrait)
    {
        if (canvasScaler != null)
        {
            // Landscape keeps the original match width scaling.
            // Portrait matches height.
            canvasScaler.matchWidthOrHeight = portrait ? 1f : baseCanvasMatch;
        }

        if (sliderRect == null)
        {
            return;
        }

        if (!portrait)
        {
            sliderRect.anchoredPosition = baseSliderPosition;
            sliderRect.sizeDelta = baseSliderSize;
            return;
        }

        // Canvas units per screen pixel for match height scaling.
        float scale = canvasScaler != null && canvasScaler.referenceResolution.y > 0f
            ? Screen.height / canvasScaler.referenceResolution.y
            : 1f;

        scale = Mathf.Max(0.0001f, scale);

        // Keep the bar inside the phone's safe area.
        Rect safeArea = Screen.safeArea;

        if (safeArea.width <= 0f || safeArea.height <= 0f)
        {
            safeArea = new Rect(0f, 0f, Screen.width, Screen.height);
        }

        float topInset = Mathf.Max(0f, Screen.height - safeArea.yMax) / scale;
        float safeCenterX = safeArea.x + safeArea.width * 0.5f;
        float horizontalOffset = (safeCenterX - Screen.width * 0.5f) / scale;

        float padding = Mathf.Abs(portraitSliderPadding);
        float halfHeight = baseSliderSize.y * 0.5f;
        float availableWidth = safeArea.width / scale;

        float width = Mathf.Min(
            baseSliderSize.x,
            Mathf.Max(120f, availableWidth - padding * 2f)
        );

        sliderRect.sizeDelta = new Vector2(width, baseSliderSize.y);

        sliderRect.anchoredPosition = new Vector2(
            baseSliderPosition.x + horizontalOffset,
            -(topInset + halfHeight + padding)
        );
    }
}

// Bonus scenes allow portrait + landscape; every other scene is landscape-only.
// This also covers the Menu and Win scenes, which have no PlayerMove component.
public static class BonusOrientationManager
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Initialize()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
        Apply(SceneManager.GetActiveScene());
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Apply(scene);
    }

    private static void Apply(Scene scene)
    {
        if (!Application.isMobilePlatform)
        {
            return;
        }

        bool allowPortrait = scene.name.StartsWith("Bonus");

        Screen.autorotateToPortrait = allowPortrait;
        Screen.autorotateToPortraitUpsideDown = false;
        Screen.autorotateToLandscapeLeft = true;
        Screen.autorotateToLandscapeRight = true;
        Screen.orientation = ScreenOrientation.AutoRotation;
    }
}

