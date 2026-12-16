
using System;
using UnityEngine;

[Serializable]
public class SimulationResult
{
    [Header("Simulation Result")]
    [SerializeField] private SimulationState finalState;
    [SerializeField] private float elapsedTime;

    [Header("Player Result")]
    [SerializeField] private float maxHealth;
    [SerializeField] private float remainingHealth;
    [SerializeField] private float damageReceived;
    [SerializeField] private bool playerEvacuated;
    [SerializeField] private bool playerDead;
    [SerializeField] private string reachedSafeZone;

    [Header("NPC Result")]
    [SerializeField] private int totalNPCs;
    [SerializeField] private int idleNPCs;
    [SerializeField] private int reactingNPCs;
    [SerializeField] private int evacuatingNPCs;
    [SerializeField] private int evacuatedNPCs;
    [SerializeField] private int blockedNPCs;

    [Header("Fire Result")]
    [SerializeField] private int totalFireSources;
    [SerializeField] private int activeFires;
    [SerializeField] private int extinguishedFires;

    [Header("Equipment Result")]
    [SerializeField] private int totalExtinguishers;
    [SerializeField] private int usedExtinguishers;
    [SerializeField] private int emptyExtinguishers;
    [SerializeField] private float totalCapacity;
    [SerializeField] private float remainingCapacity;
    [SerializeField] private float consumedCapacity;

    // Resultado general de la simulacion.

    public SimulationState FinalState => finalState;

    public float ElapsedTime => elapsedTime;

    public bool IsSuccessful =>
        finalState == SimulationState.Completed &&
        playerEvacuated &&
        !playerDead;

    // Resultado del jugador.

    public float MaxHealth => maxHealth;
    public float RemainingHealth => remainingHealth;
    public float DamageReceived => damageReceived;
    public bool PlayerEvacuated => playerEvacuated;
    public bool PlayerDead => playerDead;
    public string ReachedSafeZone => reachedSafeZone;

    // Resultado de los NPC.

    public int TotalNPCs => totalNPCs;
    public int IdleNPCs => idleNPCs;
    public int ReactingNPCs => reactingNPCs;
    public int EvacuatingNPCs => evacuatingNPCs;
    public int EvacuatedNPCs => evacuatedNPCs;
    public int BlockedNPCs => blockedNPCs;

    // Resultado de los incendios.

    public int TotalFireSources => totalFireSources;
    public int ActiveFires => activeFires;
    public int ExtinguishedFires => extinguishedFires;

    // Resultado de los extintores.

    public int TotalExtinguishers => totalExtinguishers;
    public int UsedExtinguishers => usedExtinguishers;
    public int EmptyExtinguishers => emptyExtinguishers;

    public float TotalCapacity => totalCapacity;
    public float RemainingCapacity => remainingCapacity;
    public float ConsumedCapacity => consumedCapacity;

    // Propiedades calculadas.

    public int NonEvacuatedNPCs =>
        Mathf.Max(0, totalNPCs - evacuatedNPCs);

    public float HealthPercentage =>
        maxHealth > 0f
            ? Mathf.Clamp01(
                remainingHealth / maxHealth
              ) * 100f
            : 0f;

    public float EvacuationPercentage =>
        totalNPCs > 0
            ? (float)evacuatedNPCs / totalNPCs * 100f
            : 0f;

    public float CapacityConsumedPercentage =>
        totalCapacity > 0f
            ? Mathf.Clamp01(
                consumedCapacity / totalCapacity
              ) * 100f
            : 0f;

    public string FormattedTime
    {
        get
        {
            int totalSeconds = Mathf.FloorToInt(
                Mathf.Max(0f, elapsedTime)
            );

            int minutes = totalSeconds / 60;
            int seconds = totalSeconds % 60;

            return $"{minutes:00}:{seconds:00}";
        }
    }

    public SimulationResult(
        SimulationStatistics statistics)
    {
        // Solo generar resultados a partir de
        // estadisticas finales y congeladas.

        if (statistics == null)
        {
            throw new ArgumentNullException(
                nameof(statistics)
            );
        }

        if (!statistics.StatisticsFrozen)
        {
            throw new InvalidOperationException(
                "Statistics must be frozen."
            );
        }

        // Copiar los datos de la simulacion.

        finalState = statistics.CurrentState;
        elapsedTime = statistics.ElapsedTime;

        // Copiar los datos del jugador.

        maxHealth = statistics.MaxHealth;
        remainingHealth = statistics.RemainingHealth;
        damageReceived = statistics.DamageReceived;

        playerEvacuated = statistics.PlayerEvacuated;
        playerDead = statistics.PlayerDead;
        reachedSafeZone = statistics.ReachedSafeZone;

        // Copiar los datos de los NPC.

        totalNPCs = statistics.TotalNPCs;
        idleNPCs = statistics.IdleNPCs;
        reactingNPCs = statistics.ReactingNPCs;
        evacuatingNPCs = statistics.EvacuatingNPCs;
        evacuatedNPCs = statistics.EvacuatedNPCs;
        blockedNPCs = statistics.BlockedNPCs;

        // Copiar los datos de los incendios.

        totalFireSources = statistics.TotalFireSources;
        activeFires = statistics.ActiveFires;
        extinguishedFires = statistics.ExtinguishedFires;

        // Copiar los datos de los extintores.

        totalExtinguishers = statistics.TotalExtinguishers;
        usedExtinguishers = statistics.UsedExtinguishers;
        emptyExtinguishers = statistics.EmptyExtinguishers;

        totalCapacity = statistics.TotalCapacity;
        remainingCapacity = statistics.RemainingCapacity;
        consumedCapacity = statistics.ConsumedCapacity;
    }
}

