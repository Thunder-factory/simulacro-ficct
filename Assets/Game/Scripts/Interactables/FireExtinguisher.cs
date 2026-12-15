
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(CapsuleCollider))]
public class FireExtinguisher : MonoBehaviour, IInteractable
{
    [Header("References")]
    [SerializeField] private Transform model;
    [SerializeField] private Transform sprayOrigin;

    [SerializeField]
    private ExtinguisherEffects extinguisherEffects;[SerializeField]
    private ExtinguisherCapacity extinguisherCapacity;

    [Header("Model Orientation")]
    [SerializeField]
    private Vector3 idleRotation = new Vector3(0, 90, 0);
    [SerializeField]
    private Vector3 equippedRotation = new Vector3(0, 180, 0);

    [Header("Interaction Settings")]
    [SerializeField]
    private string interactionPrompt =
        "Pick up fire extinguisher";

    [SerializeField]
    private bool interactionEnabled = true;

    [Header("Runtime State")]
    [SerializeField]
    private FireExtinguisherState currentState =
        FireExtinguisherState.Available;

    private Rigidbody extinguisherRigidbody;
    private CapsuleCollider extinguisherCollider;

    private Transform originalParent;
    private bool initialized;

    public string InteractionPrompt =>
        interactionPrompt;

    public FireExtinguisherState CurrentState =>
        currentState;

    public bool IsEquipped =>
        currentState == FireExtinguisherState.Equipped;

    public Transform SprayOrigin => sprayOrigin;

    public bool IsSpraying =>
        extinguisherEffects != null &&
        extinguisherEffects.IsSpraying;

    public bool CanSpray =>
        initialized &&
        isActiveAndEnabled &&
        IsEquipped &&
        extinguisherEffects != null &&
        extinguisherEffects.isActiveAndEnabled &&
        extinguisherCapacity != null &&
        extinguisherCapacity.isActiveAndEnabled &&
        extinguisherCapacity.HasCapacity;

    public ExtinguisherCapacity Capacity =>
        extinguisherCapacity;

    private void Awake()
    {
        // Obtener los componentes fisicos.
        extinguisherRigidbody =
            GetComponent<Rigidbody>();

        extinguisherCollider =
            GetComponent<CapsuleCollider>();

        if (model == null ||
            sprayOrigin == null ||
            extinguisherEffects == null ||
            extinguisherCapacity == null)
        {
            Debug.LogError(
                $"[FireExtinguisher] Missing references: {name}.",
                this
            );

            enabled = false;
            return;
        }

        // Guardar el contenedor original.
        originalParent = transform.parent;

        initialized = true;

        InitializeExtinguisher();
    }

    private void InitializeExtinguisher()
    {
        // El extintor comienza disponible.
        currentState =
            FireExtinguisherState.Available;

        extinguisherRigidbody.collisionDetectionMode =
            CollisionDetectionMode.Discrete;

        extinguisherRigidbody.isKinematic = true;
        extinguisherRigidbody.useGravity = false;

        extinguisherCollider.enabled = true;
        model.localRotation = Quaternion.Euler(idleRotation);
    }

    public bool CanInteract(PlayerInteraction interactor)
    {
        if (!initialized ||
            !isActiveAndEnabled ||
            !interactionEnabled ||
            interactor == null ||
            !interactor.CanShowInteractionUI ||
            IsEquipped)
        {
            return false;
        }

        PlayerEquipment equipment =
            interactor.GetComponent<PlayerEquipment>();

        // Solo permitir la recogida si el jugador
        // tiene disponible su espacio de equipamiento.
        return equipment != null &&
               equipment.CanEquipExtinguisher;
    }

    public void Interact(PlayerInteraction interactor)
    {
        if (!CanInteract(interactor))
            return;

        PlayerEquipment equipment =
            interactor.GetComponent<PlayerEquipment>();

        equipment.TryEquipExtinguisher(this);
    }

    public bool Equip(Transform equipmentAnchor)
    {
        if (!initialized ||
            !isActiveAndEnabled ||
            IsEquipped ||
            equipmentAnchor == null)
        {
            return false;
        }

        // Detener el movimiento fisico antes de equipar.
        if (!extinguisherRigidbody.isKinematic)
        {
            extinguisherRigidbody.linearVelocity =
                Vector3.zero;

            extinguisherRigidbody.angularVelocity =
                Vector3.zero;
        }

        extinguisherRigidbody.collisionDetectionMode =
            CollisionDetectionMode.Discrete;

        extinguisherRigidbody.isKinematic = true;
        extinguisherRigidbody.useGravity = false;

        // Evitar colisiones mientras esta equipado.
        extinguisherCollider.enabled = false;

        // Colocar el extintor en el anclaje.
        transform.SetParent(equipmentAnchor, false);

        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
        transform.localScale = Vector3.one;

        model.localRotation = Quaternion.Euler(equippedRotation);

        currentState =
            FireExtinguisherState.Equipped;

        Debug.Log(
            $"[FireExtinguisher] {name} equipped.",
            this
        );

        return true;
    }

    public bool Drop(
        Vector3 dropPosition,
        Quaternion dropRotation)
    {
        if (!initialized || !IsEquipped)
            return false;

        // Detener y limpiar la descarga antes de soltar.
        extinguisherEffects.ClearEffects();

        // Restaurar la jerarquia original.
        transform.SetParent(originalParent, true);

        // Colocar el objeto en el mundo.
        transform.SetPositionAndRotation(
            dropPosition,
            dropRotation
        );

        model.localRotation = Quaternion.Euler(idleRotation);

        // Restaurar las colisiones.
        extinguisherCollider.enabled = true;

        // Habilitar el comportamiento fisico.
        extinguisherRigidbody.isKinematic = false;
        extinguisherRigidbody.useGravity = true;

        extinguisherRigidbody.collisionDetectionMode =
            CollisionDetectionMode.ContinuousDynamic;

        extinguisherRigidbody.linearVelocity =
            Vector3.zero;

        extinguisherRigidbody.angularVelocity =
            Vector3.zero;

        currentState =
            FireExtinguisherState.Dropped;

        Debug.Log(
            $"[FireExtinguisher] {name} dropped.",
            this
        );

        return true;
    }

    public void SetSpraying(
        bool spraying,
        Vector3 targetPosition)
    {
        if (extinguisherEffects == null)
            return;

        if (!spraying || !CanSpray)
        {
            extinguisherEffects.StopSpray();
            return;
        }

        // Actualizar la direccion antes de emitir.
        extinguisherEffects.UpdateSprayDirection(
            targetPosition
        );

        extinguisherEffects.StartSpray();
    }

    public void StopSpraying()
    {
        if (extinguisherEffects != null)
        {
            extinguisherEffects.StopSpray();
        }
    }

    private void OnDisable()
    {
        if (extinguisherEffects != null)
        {
            extinguisherEffects.ClearEffects();
        }
    }

}
