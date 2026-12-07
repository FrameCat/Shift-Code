
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BallController : MonoBehaviour
{
    [Header("Movement")]
    public float acceleration = 15f;
    public float maxSpeed = 10f;
    public float dragSensitivity = 0.15f;

    [Header("Physics")]
    public float airControl = 0.5f;

    private Rigidbody rb;

    private Vector2 previousPointerPosition;
    private Vector2 dragInput;
    [Header("Friction")]
    public float groundFriction = 5f;
    public float airFriction = 0.5f;

    private bool isDragging;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        HandleInput();
    }

    private void FixedUpdate()
    {
        MoveBall();
    }

    private void HandleInput()
    {
        dragInput = Vector2.zero;

        bool pointerDown = Input.GetMouseButton(0);

        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            pointerDown =
                touch.phase != TouchPhase.Ended &&
                touch.phase != TouchPhase.Canceled;

            if (pointerDown)
            {
                ProcessPointer(touch.position);
            }
            else
            {
                isDragging = false;
            }
        }
        else if (pointerDown)
        {
            ProcessPointer(Input.mousePosition);
        }
        else
        {
            isDragging = false;
        }
    }

    private void ProcessPointer(Vector2 position)
    {
        if (!isDragging)
        {
            previousPointerPosition = position;
            isDragging = true;
            return;
        }

        Vector2 delta = position - previousPointerPosition;

        previousPointerPosition = position;

        dragInput = Vector2.ClampMagnitude(
            delta * dragSensitivity,
            1f
        );
    }

    private void MoveBall()
    {
        Vector3 cameraRight = Camera.main.transform.right;
        Vector3 cameraForward = Camera.main.transform.forward;

        cameraRight.y = 0f;
        cameraForward.y = 0f;

        cameraRight.Normalize();
        cameraForward.Normalize();

        Vector3 direction =
            cameraRight * dragInput.x +
            cameraForward * dragInput.y;

        float control = IsGrounded() ? 1f : airControl;

        rb.AddForce(
            direction * acceleration * control,
            ForceMode.Acceleration
        );

        float friction = IsGrounded()
    ? groundFriction
    : airFriction;

        Vector3 horizontalVelocity = new Vector3(
            rb.linearVelocity.x,
            0f,
            rb.linearVelocity.z
        );

        horizontalVelocity = Vector3.MoveTowards(
            horizontalVelocity,
            Vector3.zero,
            friction * Time.fixedDeltaTime
        );

        rb.linearVelocity = new Vector3(
            horizontalVelocity.x,
            rb.linearVelocity.y,
            horizontalVelocity.z
        );

        if (horizontalVelocity.magnitude > maxSpeed)
        {
            horizontalVelocity =
                horizontalVelocity.normalized * maxSpeed;

            rb.linearVelocity = new Vector3(
                horizontalVelocity.x,
                rb.linearVelocity.y,
                horizontalVelocity.z
            );
        }
    }

    private bool IsGrounded()
    {
        return Physics.Raycast(
            transform.position,
            Vector3.down,
            0.6f
        );
    }
}
