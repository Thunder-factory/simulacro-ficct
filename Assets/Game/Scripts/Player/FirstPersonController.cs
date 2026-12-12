
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class FirstPersonController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform playerCamera;

    [Header("Input Actions")]
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference lookAction;
    [SerializeField] private InputActionReference sprintAction;
    [SerializeField] private InputActionReference releaseCursorAction;

    [Header("Movement")]
    [SerializeField] private float walkSpeed = 3.2f;
    [SerializeField] private float sprintSpeed = 5.4f;
    [SerializeField] private float gravity = -20f;
    [SerializeField] private float groundedVelocity = -2f;

    [Header("Camera")]
    [SerializeField] private float mouseSensitivity = 0.12f;
    [SerializeField] private float verticalLookLimit = 85f;

    private CharacterController controller;
    private float verticalVelocity;
    private float cameraPitch;
    private bool initialized;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    private void OnEnable()
    {
        if (playerCamera == null ||
            moveAction?.action == null ||
            lookAction?.action == null ||
            sprintAction?.action == null ||
            releaseCursorAction?.action == null)
        {
            Debug.LogError(
                "FirstPersonController: Missing references.",
                this
            );

            enabled = false;
            return;
        }

        moveAction.action.Enable();
        lookAction.action.Enable();
        sprintAction.action.Enable();
        releaseCursorAction.action.Enable();

        initialized = true;
        SetCursorLocked(true);
    }

    private void OnDisable()
    {
        if (!initialized)
            return;

        moveAction.action.Disable();
        lookAction.action.Disable();
        sprintAction.action.Disable();
        releaseCursorAction.action.Disable();

        initialized = false;
        SetCursorLocked(false);
    }

    private void Update()
    {
        HandleCursor();

        bool cursorLocked =
            Cursor.lockState == CursorLockMode.Locked;

        if (cursorLocked)
        {
            HandleLook();
        }

        HandleMovement(cursorLocked);
    }

    private void HandleMovement(bool allowMovement)
    {
        Vector2 input = allowMovement
            ? moveAction.action.ReadValue<Vector2>()
            : Vector2.zero;

        input = Vector2.ClampMagnitude(input, 1f);

        bool isSprinting = allowMovement &&
            sprintAction.action.IsPressed();

        float currentSpeed = isSprinting
            ? sprintSpeed
            : walkSpeed;

        Vector3 direction =
            transform.right * input.x +
            transform.forward * input.y;

        Vector3 velocity = direction * currentSpeed;

        // Mantener el contacto con el suelo.
        if (controller.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = groundedVelocity;
        }

        // Aplicar gravedad.
        verticalVelocity += gravity * Time.deltaTime;
        velocity.y = verticalVelocity;

        CollisionFlags collisions =
            controller.Move(velocity * Time.deltaTime);

        if ((collisions & CollisionFlags.Below) != 0)
        {
            verticalVelocity = groundedVelocity;
        }
    }

    private void HandleLook()
    {
        Vector2 mouseDelta =
            lookAction.action.ReadValue<Vector2>();

        float mouseX = mouseDelta.x * mouseSensitivity;
        float mouseY = mouseDelta.y * mouseSensitivity;

        // Rotación horizontal del jugador.
        transform.Rotate(Vector3.up * mouseX);

        // Rotación vertical de la cámara.
        cameraPitch -= mouseY;

        cameraPitch = Mathf.Clamp(
            cameraPitch,
            -verticalLookLimit,
            verticalLookLimit
        );

        playerCamera.localRotation =
            Quaternion.Euler(cameraPitch, 0f, 0f);
    }

    private void HandleCursor()
    {
        if (releaseCursorAction.action.WasPressedThisFrame())
        {
            SetCursorLocked(false);
        }
        else if (Cursor.lockState != CursorLockMode.Locked &&
                 Mouse.current != null &&
                 Mouse.current.leftButton.wasPressedThisFrame)
        {
            SetCursorLocked(true);
        }
    }

    private void SetCursorLocked(bool locked)
    {
        Cursor.lockState = locked
            ? CursorLockMode.Locked
            : CursorLockMode.None;

        Cursor.visible = !locked;
    }
}

