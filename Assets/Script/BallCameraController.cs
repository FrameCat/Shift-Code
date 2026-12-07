using UnityEngine;
using UnityEngine.Events;

public class BallCameraController : MonoBehaviour
{

    [Header("Player")]
    public Transform player;

    [Header("Automatic Scroll")]
    public float scrollSpeed = 3.5f;

    [Header("Camera Follow")]
    public Vector3 offset = new Vector3(0f, 4f, -7f);
    public float followSmoothness = 5f;

    [Header("Lose Condition")]
    public float maxBehindDistance = 8f;
    public UnityEvent onPlayerLeftBehind;

    private float automaticZ;
    private bool gameOver;

    private void Start()
    {
        if (player == null)
        {
            enabled = false;
            return;
        }

        automaticZ = transform.position.z;
    }

    private void LateUpdate()
    {
        if (gameOver) return;

        UpdateCamera();
        CheckPlayerDistance();
    }

    private void UpdateCamera()
    {
        // Constant automatic movement
        automaticZ += scrollSpeed * Time.deltaTime;

        // Camera only catches up if the player moves too far ahead
        float playerTargetZ = player.position.z + offset.z;

        if (playerTargetZ > automaticZ)
        {
            automaticZ = playerTargetZ;
        }

        // Move camera forward only
        Vector3 targetPosition = new Vector3(
            transform.position.x,
            transform.position.y,
            automaticZ
        );

        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            followSmoothness * Time.deltaTime
        );
    }
    private void CheckPlayerDistance()
    {
        float distanceBehind = transform.position.z - player.position.z;

        if (distanceBehind >= maxBehindDistance)
        {
            gameOver = true;
            onPlayerLeftBehind?.Invoke();
        }
    }
}