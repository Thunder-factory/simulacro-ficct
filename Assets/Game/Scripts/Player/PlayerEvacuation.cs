
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(PlayerHealth))]
public class PlayerEvacuation : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private SimulationManager simulationManager;

    [SerializeField]
    private BoxCollider[] safeZoneVolumes;

    [Header("Detection Settings")]
    [SerializeField]
    private float detectionHeight = 0.1f;

    [Header("Runtime State")]
    [SerializeField]
    private bool isInsideSafeZone;

    [SerializeField]
    private bool isEvacuated;

    [SerializeField]
    private string reachedSafeZone;

    [SerializeField]
    private float evacuationTime;

    [Header("Events")]
    [SerializeField]
    private UnityEvent onPlayerEvacuated =
        new UnityEvent();

    private PlayerHealth playerHealth;
    private bool initialized;

    public bool IsInsideSafeZone => isInsideSafeZone;

    public bool IsEvacuated => isEvacuated;

    public string ReachedSafeZone => reachedSafeZone;

    public float EvacuationTime => evacuationTime;

    private void Awake()
    {
        playerHealth = GetComponent<PlayerHealth>();

        // Verificar las referencias necesarias.
        if (simulationManager == null ||
            safeZoneVolumes == null ||
            safeZoneVolumes.Length == 0)
        {
            Debug.LogError(
                "[PlayerEvacuation] Missing references.",
                this
            );

            enabled = false;
            return;
        }

        foreach (BoxCollider zone in safeZoneVolumes)
        {
            if (zone == null)
            {
                Debug.LogError(
                    "[PlayerEvacuation] Invalid safe zone.",
                    this
                );

                enabled = false;
                return;
            }
        }

        isInsideSafeZone = false;
        isEvacuated = false;
        reachedSafeZone = string.Empty;
        evacuationTime = 0f;

        initialized = true;
    }

    private void LateUpdate()
    {
        if (!initialized)
            return;

        // Detectar la zona segura actual.
        BoxCollider detectedZone = DetectSafeZone();

        isInsideSafeZone = detectedZone != null;

        // Registrar la evacuacion una sola vez.
        if (isEvacuated || !isInsideSafeZone)
            return;

        if (playerHealth.IsDead)
            return;

        // La evacuacion solo es valida durante
        // una emergencia activa.
        if (simulationManager.CurrentState !=
            SimulationState.Emergency)
        {
            return;
        }

        RegisterEvacuation(detectedZone);
    }

    private BoxCollider DetectSafeZone()
    {
        // Comprobar un punto cercano a los pies.
        Vector3 detectionPoint =
            transform.position +
            Vector3.up * detectionHeight;

        foreach (BoxCollider zone in safeZoneVolumes)
        {
            if (zone == null ||
                !zone.enabled ||
                !zone.gameObject.activeInHierarchy)
            {
                continue;
            }

            // Convertir la posicion al espacio
            // local del volumen de deteccion.
            Vector3 localPoint =
                zone.transform.InverseTransformPoint(
                    detectionPoint
                );

            Bounds localBounds = new Bounds(
                zone.center,
                zone.size
            );

            if (localBounds.Contains(localPoint))
            {
                return zone;
            }
        }

        return null;
    }

    private void RegisterEvacuation(BoxCollider zone)
    {
        if (isEvacuated)
            return;

        isEvacuated = true;

        // Obtener el nombre de la zona segura.
        SafeZone safeZone =
            zone.GetComponentInParent<SafeZone>();

        reachedSafeZone = safeZone != null
            ? safeZone.gameObject.name
            : zone.gameObject.name;

        evacuationTime =
            simulationManager.EmergencyElapsedTime;

        Debug.Log(
            $"[PlayerEvacuation] Player evacuated. " +
            $"Safe zone: {reachedSafeZone}. " +
            $"Time: {evacuationTime:F2}s.",
            this
        );

        // Notificar que el jugador ha evacuado.
        onPlayerEvacuated.Invoke();
    }
}

