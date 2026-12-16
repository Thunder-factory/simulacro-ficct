
using UnityEngine;

[DefaultExecutionOrder(150)]
public class SimulationStatistics : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SimulationManager simulationManager;
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private PlayerEvacuation playerEvacuation;

    [SerializeField] private Transform charactersContainer;
    [SerializeField] private Transform fireSourcesContainer;
    [SerializeField] private Transform fireExtinguishersContainer;

    [Header("Statistics Settings")]
    [SerializeField, Min(0.1f)]
    private float updateInterval = 0.25f;

    [Header("Simulation Statistics")]
    [SerializeField] private SimulationState currentState;
    [SerializeField] private float elapsedTime;
    [SerializeField] private bool statisticsFrozen;

    [Header("Player Statistics")]
    [SerializeField] private float maxHealth;
    [SerializeField] private float remainingHealth;
    [SerializeField] private float damageReceived;
    [SerializeField] private bool playerEvacuated;
    [SerializeField] private bool playerDead;
    [SerializeField] private string reachedSafeZone;

    [Header("NPC Statistics")]
    [SerializeField] private int totalNPCs;
    [SerializeField] private int idleNPCs;
    [SerializeField] private int reactingNPCs;
    [SerializeField] private int evacuatingNPCs;
    [SerializeField] private int evacuatedNPCs;
    [SerializeField] private int blockedNPCs;

    [SerializeField, Range(0f, 100f)]
    private float evacuationPercentage;

    [Header("Fire Statistics")]
    [SerializeField] private int totalFireSources;
    [SerializeField] private int activeFires;
    [SerializeField] private int extinguishedFires;

    [Header("Equipment Statistics")]
    [SerializeField] private int totalExtinguishers;
    [SerializeField] private int usedExtinguishers;
    [SerializeField] private int emptyExtinguishers;
    [SerializeField] private float totalCapacity;
    [SerializeField] private float remainingCapacity;
    [SerializeField] private float consumedCapacity;

    private NPCEvacuation[] npcs;
    private FireSource[] fireSources;

    private ExtinguisherCapacity[] extinguisherCapacities;

    private ExtinguisherSuppression[] extinguisherSuppressions;

    private float updateTimer;
    private bool initialized;

    // Propiedades publicas para la futura interfaz.

    public SimulationState CurrentState => currentState;
    public float ElapsedTime => elapsedTime;
    public bool StatisticsFrozen => statisticsFrozen;

    public float MaxHealth => maxHealth;
    public float RemainingHealth => remainingHealth;
    public float DamageReceived => damageReceived;
    public bool PlayerEvacuated => playerEvacuated;
    public bool PlayerDead => playerDead;
    public string ReachedSafeZone => reachedSafeZone;

    public int TotalNPCs => totalNPCs;
    public int IdleNPCs => idleNPCs;
    public int ReactingNPCs => reactingNPCs;
    public int EvacuatingNPCs => evacuatingNPCs;
    public int EvacuatedNPCs => evacuatedNPCs;
    public int BlockedNPCs => blockedNPCs;

    public float EvacuationPercentage =>
        evacuationPercentage;

    public int TotalFireSources => totalFireSources;
    public int ActiveFires => activeFires;
    public int ExtinguishedFires => extinguishedFires;

    public int TotalExtinguishers => totalExtinguishers;
    public int UsedExtinguishers => usedExtinguishers;
    public int EmptyExtinguishers => emptyExtinguishers;

    public float TotalCapacity => totalCapacity;
    public float RemainingCapacity => remainingCapacity;
    public float ConsumedCapacity => consumedCapacity;

    private void Awake()
    {
        // Verificar las referencias necesarias.
        if (simulationManager == null ||
            playerHealth == null ||
            playerEvacuation == null ||
            charactersContainer == null ||
            fireSourcesContainer == null ||
            fireExtinguishersContainer == null)
        {
            Debug.LogError(
                "[SimulationStatistics] Missing references.",
                this
            );

            enabled = false;
            return;
        }

        updateInterval =
            Mathf.Max(0.1f, updateInterval);

        // Registrar los componentes una sola vez.
        RegisterObjects();

        statisticsFrozen = false;
        updateTimer = 0f;

        initialized = true;
    }

    private void Start()
    {
        if (!initialized || statisticsFrozen)
            return;

        RefreshStatistics();
    }

    private void LateUpdate()
    {
        if (!initialized || statisticsFrozen)
            return;

        // Actualizar las estadisticas periodicamente.
        updateTimer += Time.deltaTime;

        if (updateTimer < updateInterval)
            return;

        updateTimer = 0f;

        RefreshStatistics();
    }

    private void RegisterObjects()
    {
        npcs =
            charactersContainer
                .GetComponentsInChildren<NPCEvacuation>();

        fireSources =
            fireSourcesContainer
                .GetComponentsInChildren<FireSource>();

        extinguisherCapacities =
            fireExtinguishersContainer
                .GetComponentsInChildren<ExtinguisherCapacity>();

        extinguisherSuppressions =
            fireExtinguishersContainer
                .GetComponentsInChildren<ExtinguisherSuppression>();

        Debug.Log(
            $"[SimulationStatistics] Registered: " +
            $"{npcs.Length} NPCs, " +
            $"{fireSources.Length} fire sources, " +
            $"{extinguisherCapacities.Length} extinguishers.",
            this
        );
    }

    private void RefreshStatistics()
    {
        UpdateSimulationStatistics();

        UpdatePlayerStatistics();

        UpdateNPCStatistics();

        UpdateFireStatistics();

        UpdateEquipmentStatistics();
    }

    private void UpdateSimulationStatistics()
    {
        currentState =
            simulationManager.CurrentState;

        elapsedTime =
            simulationManager.EmergencyElapsedTime;
    }

    private void UpdatePlayerStatistics()
    {
        maxHealth = playerHealth.MaxHealth;

        remainingHealth =
            playerHealth.CurrentHealth;

        // La salud no se regenera en nuestra simulacion.
        damageReceived = Mathf.Max(
            0f,
            maxHealth - remainingHealth
        );

        playerDead = playerHealth.IsDead;

        playerEvacuated =
            playerEvacuation.IsEvacuated;

        reachedSafeZone =
            playerEvacuation.ReachedSafeZone;
    }

    private void UpdateNPCStatistics()
    {
        totalNPCs = 0;
        idleNPCs = 0;
        reactingNPCs = 0;
        evacuatingNPCs = 0;
        evacuatedNPCs = 0;
        blockedNPCs = 0;

        foreach (NPCEvacuation npc in npcs)
        {
            if (npc == null)
                continue;

            totalNPCs++;

            switch (npc.CurrentState)
            {
                case NPCState.Idle:
                    idleNPCs++;
                    break;

                case NPCState.Reacting:
                    reactingNPCs++;
                    break;

                case NPCState.Evacuating:
                    evacuatingNPCs++;
                    break;

                case NPCState.Evacuated:
                    evacuatedNPCs++;
                    break;

                case NPCState.Blocked:
                    blockedNPCs++;
                    break;
            }
        }

        evacuationPercentage = totalNPCs > 0
            ? (float)evacuatedNPCs / totalNPCs * 100f
            : 0f;
    }

    private void UpdateFireStatistics()
    {
        totalFireSources = 0;
        activeFires = 0;
        extinguishedFires = 0;

        foreach (FireSource fire in fireSources)
        {
            if (fire == null)
                continue;

            totalFireSources++;

            if (fire.IsBurning)
            {
                activeFires++;
            }
        }

        // Sumar las extinciones de todos los extintores.
        foreach (
            ExtinguisherSuppression suppression
            in extinguisherSuppressions)
        {
            if (suppression == null)
                continue;

            extinguishedFires +=
                suppression.ExtinguishedFireCount;
        }
    }

    private void UpdateEquipmentStatistics()
    {
        totalExtinguishers = 0;
        usedExtinguishers = 0;
        emptyExtinguishers = 0;

        totalCapacity = 0f;
        remainingCapacity = 0f;
        consumedCapacity = 0f;

        foreach (
            ExtinguisherCapacity capacity
            in extinguisherCapacities)
        {
            if (capacity == null)
                continue;

            totalExtinguishers++;

            totalCapacity += capacity.MaxCapacity;

            remainingCapacity +=
                capacity.CurrentCapacity;

            float usedCapacity = Mathf.Max(
                0f,
                capacity.MaxCapacity -
                capacity.CurrentCapacity
            );

            consumedCapacity += usedCapacity;

            // Contar extintores que hayan descargado.
            if (usedCapacity > 0f)
            {
                usedExtinguishers++;
            }

            if (capacity.IsEmpty)
            {
                emptyExtinguishers++;
            }
        }
    }

    public void FreezeStatistics()
    {
        if (!initialized || statisticsFrozen)
            return;

        SimulationState state =
            simulationManager.CurrentState;

        // Solo congelar en estados finales.
        if (state != SimulationState.Completed &&
            state != SimulationState.Failed)
        {
            return;
        }

        // Obtener los valores exactos al finalizar,
        // sin esperar el siguiente intervalo.
        RefreshStatistics();

        statisticsFrozen = true;

        Debug.Log(
            $"[SimulationStatistics] Statistics frozen. " +
            $"State: {currentState}. " +
            $"Time: {elapsedTime:F2}s. " +
            $"NPCs evacuated: {evacuatedNPCs}/{totalNPCs}. " +
            $"Fires extinguished: {extinguishedFires}.",
            this
        );
    }

    [ContextMenu("Print Statistics")]
    private void PrintStatistics()
    {
        if (!Application.isPlaying || !initialized)
            return;

        // No modificar estadisticas ya congeladas.
        if (!statisticsFrozen)
        {
            RefreshStatistics();
        }

        Debug.Log(
            $"[SimulationStatistics]\n" +
            $"State: {currentState}\n" +
            $"Frozen: {statisticsFrozen}\n" +
            $"Elapsed Time: {elapsedTime:F2}s\n" +
            $"Health: {remainingHealth:F1}/{maxHealth}\n" +
            $"Damage Received: {damageReceived:F1}\n" +
            $"Player Evacuated: {playerEvacuated}\n" +
            $"Player Dead: {playerDead}\n" +
            $"Safe Zone: {reachedSafeZone}\n" +
            $"Total NPCs: {totalNPCs}\n" +
            $"Idle NPCs: {idleNPCs}\n" +
            $"Reacting NPCs: {reactingNPCs}\n" +
            $"Evacuating NPCs: {evacuatingNPCs}\n" +
            $"Evacuated NPCs: {evacuatedNPCs}\n" +
            $"Blocked NPCs: {blockedNPCs}\n" +
            $"Evacuation: {evacuationPercentage:F1}%\n" +
            $"Fire Sources: {totalFireSources}\n" +
            $"Active Fires: {activeFires}\n" +
            $"Fires Extinguished: {extinguishedFires}\n" +
            $"Total Extinguishers: {totalExtinguishers}\n" +
            $"Used Extinguishers: {usedExtinguishers}\n" +
            $"Empty Extinguishers: {emptyExtinguishers}\n" +
            $"Capacity Consumed: {consumedCapacity:F1}",
            this
        );
    }
}

