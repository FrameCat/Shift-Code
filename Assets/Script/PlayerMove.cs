using UnityEngine;
using TMPro;

public class PlayerMove : MonoBehaviour
{
    public enum MobileControlMode
    {
        // Hold the left/right half of the screen. Exactly the same as holding A/D.
        TapZones,
        // Slide a finger horizontally from the point where it touched the screen.
        Drag
    }

    private Rigidbody rb;

    [Header("Movement")]
    public float forwardForce = 2000f;
    public float sideForce = 2000f;

    [Header("Mobile Controls")]
    [Tooltip("Automatically enable touch controls on phones and tablets. Keep this ON so every level works on mobile.")]
    public bool autoDetectTouch = true;

    [Tooltip("Only used when Auto Detect Touch is OFF.")]
    public bool useAndroidTouch = false;

    [Tooltip("TapZones: hold the left/right half of the screen (same as A/D). Drag: slide a finger horizontally.")]
    public MobileControlMode mobileControlMode = MobileControlMode.TapZones;

    [Tooltip("Drag mode: fraction of the screen width needed to reach full steering.")]
    [Range(0.03f, 0.5f)]
    public float dragScreenPercent = 0.08f;

    [Tooltip("Drag mode: fraction of the drag ignored around the center, so the ball does not wobble.")]
    [Range(0f, 0.4f)]
    public float dragDeadZone = 0.06f;

    [Tooltip("Editor only: simulate touches with the mouse so the controls can be tested without building.")]
    public bool simulateTouchInEditor = true;

    [Header("Mobile Setup")]
    [Tooltip("Lock the game to landscape on phones and tablets.")]
    public bool lockLandscapeOnMobile = true;

    [Tooltip("Frame rate cap on mobile. 60 keeps the controls as responsive as on PC.")]
    public int mobileTargetFrameRate = 60;

    public TextMeshProUGUI scoreText;

    private float sideInput;

    private int activeFingerId = -1;
    private float touchStartX;

    private bool mouseDragging;
    private float mouseStartX;

    private int lastScore = int.MinValue;

    private bool TouchControlsActive
    {
        get
        {
            if (autoDetectTouch)
            {
                return Application.isMobilePlatform ||
                       (Application.isEditor && simulateTouchInEditor);
            }

            return useAndroidTouch;
        }
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        ApplyMobileSetup();
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused)
        {
            ResetInput();
        }
    }

    private void OnApplicationFocus(bool focused)
    {
        if (!focused)
        {
            ResetInput();
        }
    }

    private void Update()
    {
        float input = ReadKeyboardInput();

        if (TouchControlsActive)
        {
            input += ReadTouchInput();
        }

        sideInput = Mathf.Clamp(input, -1f, 1f);

        UpdateScore();
    }

    private void FixedUpdate()
    {
        rb.AddForce(0f, 0f, forwardForce * Time.fixedDeltaTime);

        if (sideInput != 0f)
        {
            rb.AddForce(
                sideForce * sideInput * Time.fixedDeltaTime,
                0f,
                0f
            );
        }
    }

    private float ReadKeyboardInput()
    {
        float input = 0f;

        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        {
            input += 1f;
        }

        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
        {
            input -= 1f;
        }

        return input;
    }

    private float ReadTouchInput()
    {
        if (mobileControlMode == MobileControlMode.Drag)
        {
            return ReadDragInput();
        }

        return ReadTapZoneInput();
    }

    // Hold the left or right half of the screen to steer at full strength,
    // exactly like holding A/D on a keyboard. This removes the need to drag a
    // finger a fixed distance before the ball reacts.
    private float ReadTapZoneInput()
    {
        float input = 0f;

        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch touch = Input.GetTouch(i);

            if (touch.phase == TouchPhase.Ended ||
                touch.phase == TouchPhase.Canceled)
            {
                continue;
            }

            input += touch.position.x < Screen.width * 0.5f ? -1f : 1f;
        }

#if UNITY_EDITOR
        // Mouse simulation so the control can be tested in the editor.
        if (simulateTouchInEditor && Input.GetMouseButton(0))
        {
            input += Input.mousePosition.x < Screen.width * 0.5f ? -1f : 1f;
        }
#endif

        return Mathf.Clamp(input, -1f, 1f);
    }

    private float ReadDragInput()
    {
        float input = 0f;
        bool activeFingerFound = false;

        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch touch = Input.GetTouch(i);

            if (activeFingerId == -1 && touch.phase == TouchPhase.Began)
            {
                activeFingerId = touch.fingerId;
                touchStartX = touch.position.x;
            }

            if (touch.fingerId != activeFingerId)
            {
                continue;
            }

            activeFingerFound = true;

            if (touch.phase == TouchPhase.Ended ||
                touch.phase == TouchPhase.Canceled)
            {
                activeFingerId = -1;
                return 0f;
            }

            input = ComputeDragInput(touch.position.x, ref touchStartX);
        }

        if (!activeFingerFound)
        {
            activeFingerId = -1;
        }

#if UNITY_EDITOR
        if (simulateTouchInEditor)
        {
            if (Input.GetMouseButtonDown(0))
            {
                mouseDragging = true;
                mouseStartX = Input.mousePosition.x;
            }

            if (mouseDragging && Input.GetMouseButton(0))
            {
                input = ComputeDragInput(Input.mousePosition.x, ref mouseStartX);
            }

            if (Input.GetMouseButtonUp(0))
            {
                mouseDragging = false;
            }
        }
#endif

        return input;
    }

    private float ComputeDragInput(float currentX, ref float startX)
    {
        float maxDragDistance = GetMaxDragDistance();
        float dragDistance = currentX - startX;

        // If the finger goes past full steering, move the origin so the player
        // can reverse direction immediately instead of running out of screen.
        if (Mathf.Abs(dragDistance) > maxDragDistance)
        {
            startX = currentX - Mathf.Sign(dragDistance) * maxDragDistance;
            dragDistance = Mathf.Sign(dragDistance) * maxDragDistance;
        }

        float normalized = dragDistance / maxDragDistance;
        float sign = Mathf.Sign(normalized);
        float magnitude = Mathf.Abs(normalized);

        if (dragDeadZone > 0f)
        {
            magnitude = Mathf.InverseLerp(dragDeadZone, 1f, magnitude);
        }

        return sign * Mathf.Clamp01(magnitude);
    }

    private float GetMaxDragDistance()
    {
        float byScreen = Screen.width * dragScreenPercent;

        // Keep the physical drag distance similar on phones with very
        // different resolutions, so high-density screens do not require a
        // huge finger movement.
        float byDpi = Screen.dpi > 0f ? Screen.dpi * 0.45f : byScreen;

        return Mathf.Max(40f, Mathf.Min(byScreen, byDpi));
    }

    private void UpdateScore()
    {
        if (scoreText == null)
        {
            return;
        }

        int score = Mathf.RoundToInt(transform.position.z);

        if (score == lastScore)
        {
            return;
        }

        lastScore = score;
        scoreText.text = score.ToString();
    }

    private void ApplyMobileSetup()
    {
        if (!Application.isMobilePlatform)
        {
            return;
        }

        if (mobileTargetFrameRate > 0)
        {
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = mobileTargetFrameRate;
        }

        if (lockLandscapeOnMobile)
        {
            Screen.autorotateToPortrait = false;
            Screen.autorotateToPortraitUpsideDown = false;
            Screen.autorotateToLandscapeLeft = true;
            Screen.autorotateToLandscapeRight = true;
            Screen.orientation = ScreenOrientation.AutoRotation;
        }
    }

    private void ResetInput()
    {
        sideInput = 0f;
        activeFingerId = -1;
        mouseDragging = false;
    }
}
