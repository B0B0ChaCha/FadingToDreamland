
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float sprintSpeed = 8f;
    [SerializeField] private float gravity = -9.81f;

    [Header("Camera Settings")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private float mouseSensitivity = 2f;
    [SerializeField] private float maxLookAngle = 80f;

    // Slow down trap
    private float movementSpeedMultiplier = 1f;

    private float slowTimeRemaining;

    public bool IsSlowed => slowTimeRemaining > 0f;

    private CharacterController controller;

    private float verticalVelocity;
    private float cameraRotation;

    private bool canMove = true;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    private void Start()
    {
        SetCursorLocked(true);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            SetCursorLocked(
                Cursor.lockState != CursorLockMode.Locked
            );
        }

        if (!canMove)
            return;

        UpdateSlowEffect();
        HandleMovement();
        HandleMouseLook();
    }

    private void HandleMovement()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        Vector3 moveDirection =
            transform.right * horizontal +
            transform.forward * vertical;

        moveDirection = Vector3.ClampMagnitude(
            moveDirection, 1f
        );

        bool isSprinting =
            Input.GetKey(KeyCode.LeftShift);

        float currentSpeed =
            (isSprinting ? sprintSpeed : moveSpeed)
            * movementSpeedMultiplier;

        if (controller.isGrounded &&
            verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }

        verticalVelocity += gravity * Time.deltaTime;

        Vector3 velocity =
            moveDirection * currentSpeed;

        velocity.y = verticalVelocity;

        controller.Move(
            velocity * Time.deltaTime
        );
    }

    private void HandleMouseLook()
    {
        if (Cursor.lockState != CursorLockMode.Locked)
            return;

        float mouseX =
            Input.GetAxis("Mouse X") * mouseSensitivity;

        float mouseY =
            Input.GetAxis("Mouse Y") * mouseSensitivity;

        cameraRotation -= mouseY;

        cameraRotation = Mathf.Clamp(
            cameraRotation,
            -maxLookAngle,
            maxLookAngle
        );

        playerCamera.transform.localRotation =
            Quaternion.Euler(cameraRotation, 0f, 0f);

        transform.Rotate(Vector3.up * mouseX);
    }

    public void SetMovementEnabled(bool enabled)
    {
        canMove = enabled;
    }

    public void SetCursorLocked(bool locked)
    {
        Cursor.lockState = locked
            ? CursorLockMode.Locked
            : CursorLockMode.None;

        Cursor.visible = !locked;
    }

    public void IncreaseMovementSpeed(float amount)
    {
        moveSpeed += amount;
        sprintSpeed += amount;
    }

    public void ApplySlowEffect(float multiplier, float duration)
    {
        if (duration <= 0f)
            return;

        movementSpeedMultiplier = Mathf.Min(
            movementSpeedMultiplier,
            Mathf.Clamp(multiplier, 0.1f, 1f)
        );

        slowTimeRemaining = Mathf.Max(
            slowTimeRemaining,
            duration
        );

        Debug.Log("Player movement slowed.");
    }

    private void UpdateSlowEffect()
    {
        if (slowTimeRemaining <= 0f)
            return;

        slowTimeRemaining -= Time.deltaTime;

        if (slowTimeRemaining <= 0f)
        {
            slowTimeRemaining = 0f;

            movementSpeedMultiplier = 1f;

            Debug.Log("Player movement restored.");
        }
    }
}
