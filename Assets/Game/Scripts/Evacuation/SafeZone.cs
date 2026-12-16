
using UnityEngine;
using UnityEngine.AI;

public class SafeZone : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private BoxCollider detectionZone;
    [SerializeField] private Transform arrivalPointsContainer;

    [Header("Navigation Settings")]
    [SerializeField, Min(0.01f)]
    private float sampleDistance = 0.5f;

    [Header("Runtime State")]
    [SerializeField] private int totalArrivalPoints;
    [SerializeField] private int validArrivalPoints;

    private bool initialized;

    public int TotalArrivalPoints => totalArrivalPoints;
    public int ValidArrivalPoints => validArrivalPoints;
    public bool IsAvailable =>
        initialized &&
        isActiveAndEnabled &&
        detectionZone != null &&
        detectionZone.enabled;

    private void Awake()
    {
        // Validar las referencias de la zona segura.
        if (detectionZone == null ||
            arrivalPointsContainer == null)
        {
            Debug.LogError(
                "[SafeZone] Missing references.",
                this
            );

            enabled = false;
            return;
        }

        totalArrivalPoints =
            arrivalPointsContainer.childCount;

        initialized = true;
    }

    private void Start()
    {
        ValidateArrivalPoints();
    }

    public bool ContainsPosition(Vector3 worldPosition)
    {
        if (!IsAvailable)
            return false;

        // Convertir la posicion al espacio local del collider.
        Vector3 localPosition =
            detectionZone.transform.InverseTransformPoint(
                worldPosition
            );

        Bounds localBounds = new Bounds(
            detectionZone.center,
            detectionZone.size
        );

        return localBounds.Contains(localPosition);
    }

    public bool TryGetArrivalPoint(
        int index,
        out Vector3 position)
    {
        position = Vector3.zero;

        if (!IsAvailable ||
            index < 0 ||
            index >= arrivalPointsContainer.childCount)
            return false;

        Transform point =
            arrivalPointsContainer.GetChild(index);

        if (!point.gameObject.activeInHierarchy)
            return false;

        // Buscar una posicion cercana sobre el NavMesh.
        if (!NavMesh.SamplePosition(
            point.position,
            out NavMeshHit hit,
            sampleDistance,
            NavMesh.AllAreas))
            return false;

        // Evitar destinos fuera de la zona segura.
        // Se permite una pequena tolerancia vertical
        // al comprobar posiciones cercanas al suelo.
        if (!ContainsPosition(
            hit.position + Vector3.up * 0.1f))
            return false;

        position = hit.position;

        return true;
    }

    private void ValidateArrivalPoints()
    {
        validArrivalPoints = 0;

        totalArrivalPoints =
            arrivalPointsContainer.childCount;

        for (int i = 0; i < totalArrivalPoints; i++)
        {
            if (TryGetArrivalPoint(i, out _))
            {
                validArrivalPoints++;
            }
            else
            {
                Debug.LogWarning(
                    $"[SafeZone] Invalid arrival point: " +
                    $"{arrivalPointsContainer.GetChild(i).name}",
                    this
                );
            }
        }

        Debug.Log(
            $"[SafeZone] {name}: " +
            $"{validArrivalPoints}/{totalArrivalPoints} " +
            "valid arrival points.",
            this
        );
    }

    [ContextMenu("Test Validate Arrival Points")]
    private void TestValidateArrivalPoints()
    {
        if (!Application.isPlaying || !initialized)
            return;

        ValidateArrivalPoints();
    }

    private void OnDrawGizmosSelected()
    {
        // Dibujar el volumen de la zona segura.
        if (detectionZone != null)
        {
            Gizmos.color = new Color(
                0.2f, 0.8f, 0.3f, 0.8f
            );

            Matrix4x4 previousMatrix = Gizmos.matrix;

            Gizmos.matrix =
                detectionZone.transform.localToWorldMatrix;

            Gizmos.DrawWireCube(
                detectionZone.center,
                detectionZone.size
            );

            Gizmos.matrix = previousMatrix;
        }

        // Visualizar las posiciones de llegada.
        if (arrivalPointsContainer == null)
            return;

        Gizmos.color = Color.green;

        foreach (Transform point in arrivalPointsContainer)
        {
            Gizmos.DrawWireSphere(
                point.position,
                0.3f
            );

            Gizmos.DrawLine(
                point.position,
                point.position + Vector3.up * 0.6f
            );
        }
    }
}
