
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerHealth))]
[RequireComponent(typeof(FirstPersonController))]
public class PlayerInteraction : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private InputActionReference interactAction;

    [Header("Interaction Settings")]
    [SerializeField, Min(0.1f)]
    private float interactionDistance = 3f;

    [SerializeField]
    private LayerMask interactionLayers = ~0;

    [SerializeField]
    private bool showDebugRay = true;

    [Header("Runtime State")]
    [SerializeField] private bool hasInteractable;
    [SerializeField] private string currentTargetName;
    [SerializeField] private string currentPrompt;
    [SerializeField] private float currentTargetDistance;

    private PlayerHealth playerHealth;
    private FirstPersonController playerController;

    private IInteractable currentInteractable;
    private MonoBehaviour currentInteractableBehaviour;

    private bool initialized;

    public bool HasInteractable => hasInteractable;

    public string CurrentPrompt => currentPrompt;

    public float CurrentTargetDistance =>
        currentTargetDistance;

    public IInteractable CurrentInteractable =>
        currentInteractable;
    
    public bool CanShowInteractionUI =>
        initialized &&
        isActiveAndEnabled &&
        CanPlayerInteract();

    private void Awake()
    {
        playerHealth = GetComponent<PlayerHealth>();

        playerController =
            GetComponent<FirstPersonController>();

        // Verificar las referencias necesarias.
        if (playerCamera == null ||
            interactAction == null ||
            interactAction.action == null)
        {
            Debug.LogError(
                "[PlayerInteraction] Missing references.",
                this
            );

            enabled = false;
            return;
        }

        ClearTarget();

        initialized = true;
    }

    private void OnEnable()
    {
        if (!initialized)
            return;

        interactAction.action.Enable();
    }

    private void OnDisable()
    {
        if (!initialized)
            return;

        interactAction.action.Disable();

        ClearTarget();
    }

    private void LateUpdate()
    {
        if (!initialized)
            return;

        // Impedir interacciones cuando el jugador
        // esta muerto o no tiene control de la camara.
        if (!CanPlayerInteract())
        {
            ClearTarget();
            return;
        }

        DetectInteractable();

        // Ejecutar una sola interaccion por pulsacion.
        if (interactAction.action.WasPressedThisFrame())
        {
            TryInteract();
        }
    }

    private bool CanPlayerInteract()
    {
        return !playerHealth.IsDead &&
               playerController.isActiveAndEnabled &&
               Cursor.lockState == CursorLockMode.Locked;
    }

    private void DetectInteractable()
    {
        // Lanzar un rayo desde el centro de la camara.
        Ray ray = playerCamera.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f)
        );

        bool hitDetected = Physics.Raycast(
            ray,
            out RaycastHit hit,
            interactionDistance,
            interactionLayers,
            QueryTriggerInteraction.Ignore
        );

        if (showDebugRay)
        {
            Debug.DrawRay(
                ray.origin,
                ray.direction * interactionDistance,
                hitDetected ? Color.yellow : Color.red
            );
        }

        if (!hitDetected)
        {
            ClearTarget();
            return;
        }

        // Buscar el comportamiento interactivo
        // en el objeto detectado o sus padres.
        IInteractable interactable =
            hit.collider.GetComponentInParent<IInteractable>();

        MonoBehaviour behaviour =
            interactable as MonoBehaviour;

        if (behaviour == null ||
            !behaviour.isActiveAndEnabled ||
            !interactable.CanInteract(this))
        {
            ClearTarget();
            return;
        }

        currentInteractable = interactable;
        currentInteractableBehaviour = behaviour;

        hasInteractable = true;
        currentTargetName = behaviour.gameObject.name;
        currentPrompt = interactable.InteractionPrompt;
        currentTargetDistance = hit.distance;

        if (showDebugRay)
        {
            Debug.DrawRay(
                ray.origin,
                ray.direction * hit.distance,
                Color.green
            );
        }
    }

    private void TryInteract()
    {
        // Verificar nuevamente la disponibilidad
        // del objeto antes de ejecutar la interaccion.
        if (!hasInteractable ||
            currentInteractableBehaviour == null ||
            !currentInteractableBehaviour.isActiveAndEnabled ||
            !CanPlayerInteract())
            return;

        if (!currentInteractable.CanInteract(this))
        {
            ClearTarget();
            return;
        }

        currentInteractable.Interact(this);

        // Actualizar inmediatamente el objetivo.
        if (isActiveAndEnabled && CanPlayerInteract())
        {
            DetectInteractable();
        }
        else
        {
            ClearTarget();
        }
    }

    private void ClearTarget()
    {
        currentInteractable = null;
        currentInteractableBehaviour = null;

        hasInteractable = false;
        currentTargetName = string.Empty;
        currentPrompt = string.Empty;
        currentTargetDistance = 0f;
    }
}

