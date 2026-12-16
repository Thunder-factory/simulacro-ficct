
using UnityEngine;

[RequireComponent(typeof(FireExtinguisher))]
[DefaultExecutionOrder(50)]
public class ExtinguisherSuppression : MonoBehaviour
{
    [Header("Suppression Settings")]
    [SerializeField, Min(0.1f)]
    private float extinguishingRange = 3f;

    [SerializeField, Min(0.1f)]
    private float extinguishingDuration = 3f;

    [SerializeField, Min(0.01f)]
    private float extinguishingRadius = 0.15f;

    [SerializeField]
    private LayerMask detectionLayers = ~0;

    [SerializeField]
    private bool showDebugRay = true;

    [Header("Runtime State")]
    [SerializeField] private FireSource currentTarget;

    [SerializeField]
    private float extinguishingElapsedTime;

    [SerializeField, Range(0f, 1f)]
    private float extinguishingProgress;

    [SerializeField]
    private int extinguishedFireCount;

    private FireExtinguisher extinguisher;
    private Transform sprayOrigin;
    private bool initialized;

    public FireSource CurrentTarget =>
        currentTarget;

    public float ExtinguishingProgress =>
        extinguishingProgress;

    public float ExtinguishingElapsedTime =>
        extinguishingElapsedTime;

    public int ExtinguishedFireCount =>
        extinguishedFireCount;

    public bool IsExtinguishing =>
        currentTarget != null &&
        extinguisher != null &&
        extinguisher.IsSpraying;

    private void Awake()
    {
        extinguisher =
            GetComponent<FireExtinguisher>();

        sprayOrigin = extinguisher.SprayOrigin;

        if (sprayOrigin == null)
        {
            Debug.LogError(
                $"[ExtinguisherSuppression] " +
                $"Missing SprayOrigin: {name}.",
                this
            );

            enabled = false;
            return;
        }

        extinguishedFireCount = 0;

        initialized = true;

        ResetProgress();
    }

    private void LateUpdate()
    {
        if (!initialized)
            return;

        // Solo aplicar la extincion mientras
        // el extintor este equipado y descargando.
        if (!extinguisher.IsEquipped ||
            !extinguisher.CanSpray ||
            !extinguisher.IsSpraying)
        {
            ResetProgress();
            return;
        }

        FireSource detectedFire =
            DetectFireSource();

        // Reiniciar si no existe un incendio valido.
        if (detectedFire == null)
        {
            ResetProgress();
            return;
        }

        // Cada incendio requiere su propio tiempo
        // de aplicacion continua.
        if (currentTarget != detectedFire)
        {
            ResetProgress();

            currentTarget = detectedFire;

            Debug.Log(
                $"[ExtinguisherSuppression] " +
                $"Target acquired: {currentTarget.name}.",
                this
            );
        }

        ApplySuppression();
    }

    private FireSource DetectFireSource()
    {
        Vector3 origin = sprayOrigin.position;
        Vector3 direction = sprayOrigin.forward;

        // Detectar incendios y obstaculos,
        // incluyendo los colliders Trigger.
        RaycastHit[] hits = Physics.SphereCastAll(
            origin,
            extinguishingRadius,
            direction,
            extinguishingRange,
            detectionLayers,
            QueryTriggerInteraction.Collide
        );

        FireSource closestFire = null;

        float closestFireDistance =
            float.PositiveInfinity;

        float closestObstacleDistance =
            float.PositiveInfinity;

        foreach (RaycastHit hit in hits)
        {
            Collider hitCollider = hit.collider;

            if (hitCollider == null)
                continue;

            // Ignorar los colliders del propio extintor.
            if (hitCollider.transform.IsChildOf(transform))
                continue;

            // Identificar los triggers de incendio.
            if (hitCollider.isTrigger)
            {
                FireDamage fireDamage =
                    hitCollider.GetComponent<FireDamage>();

                // Ignorar humo y otras zonas Trigger.
                if (fireDamage == null)
                    continue;

                FireSource fire =
                    hitCollider.GetComponentInParent<FireSource>();

                if (fire != null &&
                    fire.isActiveAndEnabled &&
                    fire.IsBurning &&
                    hit.distance < closestFireDistance)
                {
                    closestFire = fire;
                    closestFireDistance = hit.distance;
                }

                continue;
            }

            // Registrar el obstaculo fisico mas cercano.
            if (hit.distance < closestObstacleDistance)
            {
                closestObstacleDistance = hit.distance;
            }
        }

        // El incendio debe encontrarse antes
        // que cualquier obstaculo fisico.
        bool validTarget =
            closestFire != null &&
            closestFireDistance < closestObstacleDistance;

        if (showDebugRay)
        {
            Debug.DrawRay(
                origin,
                direction * extinguishingRange,
                validTarget ? Color.green : Color.red
            );
        }

        return validTarget ? closestFire : null;
    }

    private void ApplySuppression()
    {
        if (currentTarget == null ||
            !currentTarget.IsBurning)
        {
            ResetProgress();
            return;
        }

        // Limitar la aplicacion a la carga disponible.
        float effectiveDuration = Mathf.Min(
            Time.deltaTime,
            extinguisher.Capacity.RemainingSprayTime
        );

        extinguishingElapsedTime = Mathf.Min(
            extinguishingDuration,
            extinguishingElapsedTime + effectiveDuration
        );

        extinguishingProgress = Mathf.Clamp01(
            extinguishingElapsedTime /
            extinguishingDuration
        );

        if (extinguishingProgress < 1f)
            return;

        CompleteExtinguishing();
    }

    private void CompleteExtinguishing()
    {
        if (currentTarget == null ||
            !currentTarget.IsBurning)
        {
            ResetProgress();
            return;
        }

        FireSource extinguishedFire = currentTarget;

        // Reutilizar el sistema de incendios existente.
        extinguishedFire.Extinguish();

        if (!extinguishedFire.IsBurning)
        {
            extinguishedFireCount++;

            Debug.Log(
                $"[ExtinguisherSuppression] " +
                $"{extinguishedFire.name} extinguished. " +
                $"Total: {extinguishedFireCount}.",
                this
            );
        }

        ResetProgress();
    }

    private void ResetProgress()
    {
        currentTarget = null;
        extinguishingElapsedTime = 0f;
        extinguishingProgress = 0f;
    }

    private void OnDisable()
    {
        ResetProgress();
    }
}