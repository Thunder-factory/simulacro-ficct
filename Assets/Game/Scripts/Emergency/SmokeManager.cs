
using UnityEngine;

public class SmokeManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform fireSourcesContainer;
    [SerializeField] private Transform smokeZonesContainer;

    [Header("Smoke Settings")]
    [SerializeField, Min(0f)]
    private float fireInfluenceRadius = 8f;

    [SerializeField, Min(0f)]
    private float floorHeightTolerance = 0.5f;

    [SerializeField, Min(0.1f)]
    private float checkInterval = 0.5f;

    [SerializeField]
    private LayerMask smokeBlockingLayers = ~0;

    [Header("Runtime State")]
    [SerializeField] private bool systemActive;
    [SerializeField] private int totalSmokeZones;
    [SerializeField] private int activeSmokeZones;

    [SerializeField, Range(0f, 1f)]
    private float averageSmokeDensity;

    private FireSource[] fireSources;
    private SmokeController[] smokeZones;

    private float checkTimer;
    private bool initialized;

    public bool SystemActive => systemActive;
    public int TotalSmokeZones => totalSmokeZones;
    public int ActiveSmokeZones => activeSmokeZones;
    public float AverageSmokeDensity => averageSmokeDensity;

    private void Awake()
    {
        systemActive = false;
        checkTimer = 0f;

        // Validar las referencias de los contenedores.
        if (fireSourcesContainer == null ||
            smokeZonesContainer == null)
        {
            Debug.LogError(
                "[SmokeManager] Missing container references.",
                this
            );

            enabled = false;
            return;
        }

        // Registrar los incendios y las zonas de humo.
        fireSources = fireSourcesContainer
            .GetComponentsInChildren<FireSource>();

        smokeZones = smokeZonesContainer
            .GetComponentsInChildren<SmokeController>();

        totalSmokeZones = smokeZones.Length;
        activeSmokeZones = 0;
        averageSmokeDensity = 0f;

        initialized = true;

        Debug.Log(
            $"[SmokeManager] Registered {totalSmokeZones} smoke zones.",
            this
        );
    }

    private void Update()
    {
        if (!initialized)
            return;

        if (systemActive)
        {
            checkTimer += Time.deltaTime;

            if (checkTimer >= checkInterval)
            {
                checkTimer = 0f;
                UpdateSmokeZones();
            }
        }

        UpdateSmokeStatistics();
    }

    public void StartSmokeSystem()
    {
        if (!initialized ||
            !isActiveAndEnabled ||
            systemActive)
            return;

        systemActive = true;

        // Forzar una comprobacion en el siguiente Update.
        checkTimer = checkInterval;

        Debug.Log(
            "[SmokeManager] Smoke system started.",
            this
        );
    }

    private void UpdateSmokeZones()
    {
        foreach (SmokeController zone in smokeZones)
        {
            if (zone == null || !zone.isActiveAndEnabled)
                continue;

            bool hasNearbyFire = HasNearbyFire(zone);

            if (hasNearbyFire)
            {
                zone.StartSmoke();
            }
            else
            {
                zone.StopSmoke();
            }
        }
    }

    private bool HasNearbyFire(SmokeController zone)
    {
        foreach (FireSource source in fireSources)
        {
            if (source == null ||
                !source.isActiveAndEnabled ||
                !source.IsBurning)
                continue;

            if (CanAffectZone(source, zone))
                return true;
        }

        return false;
    }

    private bool CanAffectZone(
        FireSource source,
        SmokeController zone)
    {
        Vector3 origin =
            source.transform.position + Vector3.up;

        Vector3 destination =
            zone.transform.position + Vector3.up;

        // Evitar la influencia directa entre pisos.
        if (Mathf.Abs(origin.y - destination.y) >
            floorHeightTolerance)
            return false;

        float distance = Vector3.Distance(
            origin,
            destination
        );

        if (distance > fireInfluenceRadius)
            return false;

        // Si ambos objetos comparten posicion,
        // no es necesario comprobar obstaculos.
        if (distance <= 0.01f)
            return true;

        // Comprobar si existe una pared u otro obstaculo.
        bool blocked = Physics.Linecast(
            origin,
            destination,
            smokeBlockingLayers,
            QueryTriggerInteraction.Ignore
        );

        return !blocked;
    }

    private void UpdateSmokeStatistics()
    {
        activeSmokeZones = 0;

        float totalDensity = 0f;
        int validZones = 0;

        foreach (SmokeController zone in smokeZones)
        {
            if (zone == null)
                continue;

            validZones++;
            totalDensity += zone.SmokeDensity;

            if (zone.IsGeneratingSmoke ||
                zone.SmokeDensity > 0f)
            {
                activeSmokeZones++;
            }
        }

        averageSmokeDensity = validZones > 0
            ? totalDensity / validZones
            : 0f;
    }

    public void StopSmokeSystem()
    {
        if (!initialized)
            return;

        systemActive = false;
        checkTimer = 0f;

        // Detener la acumulacion de todas las zonas.
        // El humo existente se disipa progresivamente.
        foreach (SmokeController zone in smokeZones)
        {
            if (zone != null)
            {
                zone.StopSmoke();
            }
        }

        Debug.Log(
            "[SmokeManager] Smoke system stopped.",
            this
        );
    }

    public void ClearAllSmoke()
    {
        if (!initialized)
            return;

        systemActive = false;
        checkTimer = 0f;

        foreach (SmokeController zone in smokeZones)
        {
            if (zone != null)
            {
                zone.ClearSmoke();
            }
        }

        UpdateSmokeStatistics();

        Debug.Log(
            "[SmokeManager] All smoke zones cleared.",
            this
        );
    }

    private void OnDisable()
    {
        if (initialized)
        {
            ClearAllSmoke();
        }
    }

    [ContextMenu("Test Start Smoke System")]
    private void TestStartSmokeSystem()
    {
        if (Application.isPlaying)
        {
            StartSmokeSystem();
        }
    }

    [ContextMenu("Test Stop Smoke System")]
    private void TestStopSmokeSystem()
    {
        if (Application.isPlaying)
        {
            StopSmokeSystem();
        }
    }

    [ContextMenu("Test Clear All Smoke")]
    private void TestClearAllSmoke()
    {
        if (Application.isPlaying)
        {
            ClearAllSmoke();
        }
    }
}

