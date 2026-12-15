
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerInteraction))]
[RequireComponent(typeof(PlayerHealth))]
public class PlayerEquipment : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private Transform equipmentAnchor;
    [SerializeField] private InputActionReference dropAction;
    [SerializeField]
    private InputActionReference useAction;

    [Header("Drop Settings")]
    [SerializeField, Min(0.5f)]
    private float dropDistance = 1.2f;

    [SerializeField]
    private float dropHeight = 0.6f;

    [SerializeField, Min(0.1f)]
    private float dropClearanceRadius = 0.45f;

    [SerializeField]
    private LayerMask dropBlockingLayers = ~0;

    [Header("Spray Settings")]
    [SerializeField, Min(0.1f)]
    private float sprayAimDistance = 4f;

    [Header("Runtime State")]
    [SerializeField]
    private FireExtinguisher equippedExtinguisher;

    private PlayerInteraction playerInteraction;
    private bool initialized;

    private bool useArmed;

    public FireExtinguisher EquippedExtinguisher =>
        equippedExtinguisher;

    public bool HasExtinguisher =>
        equippedExtinguisher != null;

    public bool CanEquipExtinguisher =>
        initialized &&
        isActiveAndEnabled &&
        playerInteraction.CanShowInteractionUI &&
        !HasExtinguisher;

    private void Awake()
    {
        playerInteraction =
            GetComponent<PlayerInteraction>();

        // Verificar las referencias necesarias.
        if (playerCamera == null ||
            equipmentAnchor == null ||
            dropAction == null ||
            dropAction.action == null ||
            useAction == null ||
            useAction.action == null)
        {
            Debug.LogError(
                "[PlayerEquipment] Missing references.",
                this
            );

            enabled = false;
            useArmed = false;
            return;
        }

        equippedExtinguisher = null;
        initialized = true;
    }

    private void OnEnable()
    {
        if (!initialized)
            return;

        dropAction.action.Enable();
        useAction.action.Enable();

        useArmed = false;
    }

    private void OnDisable()
    {
        if (!initialized)
            return;

        dropAction.action.Disable();
        useAction.action.Disable();

        StopEquippedSpray();

        useArmed = false;
    }


    private void LateUpdate()
    {
        if (!initialized)
            return;

        // Detener la descarga si el jugador
        // pierde el control o muere.
        if (!playerInteraction.CanShowInteractionUI)
        {
            StopEquippedSpray();
            useArmed = false;
            return;
        }

        // Dar prioridad a la accion de soltar.
        if (dropAction.action.WasPressedThisFrame())
        {
            StopEquippedSpray();

            TryDropExtinguisher();

            useArmed = false;
            return;
        }

        UpdateEquippedSpray();
    }


    public bool TryEquipExtinguisher(
        FireExtinguisher extinguisher)
    {
        if (!CanEquipExtinguisher ||
            extinguisher == null ||
            !extinguisher.CanInteract(playerInteraction))
        {
            return false;
        }

        if (!extinguisher.Equip(equipmentAnchor))
            return false;

        equippedExtinguisher = extinguisher;
        // Evitar descargar mientras se recoge el objeto.
        useArmed = false;

        Debug.Log(
            $"[PlayerEquipment] Equipped: " +
            $"{extinguisher.name}.",
            this
        );

        return true;
    }

    public bool TryDropExtinguisher()
    {
        if (!initialized ||
            !isActiveAndEnabled ||
            !HasExtinguisher ||
            !playerInteraction.CanShowInteractionUI)
        {
            return false;
        }

        // Obtener una direccion horizontal.
        Vector3 forward = Vector3.ProjectOnPlane(
            playerCamera.transform.forward,
            Vector3.up
        );

        if (forward.sqrMagnitude < 0.001f)
        {
            forward = transform.forward;
        }

        forward.Normalize();

        // Calcular una posicion delante del jugador.
        Vector3 dropPosition =
            transform.position +
            forward * dropDistance +
            Vector3.up * dropHeight;

        Quaternion dropRotation =
            Quaternion.LookRotation(
                forward,
                Vector3.up
            );

        // Comprobar el espacio antes de soltar.
        if (!IsDropPositionClear(dropPosition))
        {
            Debug.Log(
                "[PlayerEquipment] Drop position blocked.",
                this
            );

            return false;
        }

        FireExtinguisher extinguisher =
            equippedExtinguisher;

        if (!extinguisher.Drop(
            dropPosition,
            dropRotation))
        {
            return false;
        }

        equippedExtinguisher = null;

        Debug.Log(
            $"[PlayerEquipment] Released: " +
            $"{extinguisher.name}.",
            this
        );

        return true;
    }

    private bool IsDropPositionClear(
        Vector3 dropPosition)
    {
        // Centro aproximado del volumen del extintor.
        Vector3 targetCenter =
            dropPosition + Vector3.up * 0.33f;

        Vector3 origin =
            transform.position +
            Vector3.up * (dropHeight + 0.33f);

        Vector3 direction = targetCenter - origin;

        float distance = direction.magnitude;

        Physics.SyncTransforms();

        // Verificar que no exista un obstaculo
        // superpuesto al inicio de la consulta.
        if (Physics.CheckSphere(
            origin,
            dropClearanceRadius,
            dropBlockingLayers,
            QueryTriggerInteraction.Ignore))
        {
            return false;
        }

        // Evitar soltar el objeto a traves de paredes.
        if (distance > 0.001f &&
            Physics.SphereCast(
                origin,
                dropClearanceRadius,
                direction.normalized,
                out RaycastHit hit,
                distance,
                dropBlockingLayers,
                QueryTriggerInteraction.Ignore))
        {
            return false;
        }

        // Comprobar que el destino este libre.
        return !Physics.CheckSphere(
            targetCenter,
            dropClearanceRadius,
            dropBlockingLayers,
            QueryTriggerInteraction.Ignore
        );
    }


    private void UpdateEquippedSpray()
    {
        bool usePressed =
            useAction.action.IsPressed();

        // Exigir que se libere el boton antes
        // de comenzar una nueva descarga.
        if (!usePressed)
        {
            useArmed = true;

            StopEquippedSpray();
            return;
        }

        if (!HasExtinguisher ||
            !equippedExtinguisher.CanSpray)
        {
            useArmed = false;

            StopEquippedSpray();
            return;
        }

        if (!useArmed)
            return;

        // Obtener un objetivo delante de la camara.
        Ray aimRay =
            playerCamera.ViewportPointToRay(
                new Vector3(0.5f, 0.5f, 0f)
            );

        Vector3 targetPosition =
            aimRay.GetPoint(sprayAimDistance);

        equippedExtinguisher.SetSpraying(
            true,
            targetPosition
        );
    }

    private void StopEquippedSpray()
    {
        if (equippedExtinguisher != null)
        {
            equippedExtinguisher.StopSpraying();
        }
    }

}

