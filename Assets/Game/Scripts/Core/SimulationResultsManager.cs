
using UnityEngine;
using UnityEngine.Events;

public class SimulationResultsManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private SimulationManager simulationManager;

    [SerializeField]
    private SimulationStatistics simulationStatistics;

    [Header("Runtime State")]
    [SerializeField]
    private bool hasResult;

    [SerializeField]
    private SimulationResult finalResult;

    [Header("Events")]
    [SerializeField]
    private UnityEvent onResultsGenerated =
        new UnityEvent();

    private bool initialized;

    public bool HasResult => hasResult;

    public SimulationResult FinalResult => finalResult;

    private void Awake()
    {
        // Verificar las referencias necesarias.

        if (simulationManager == null ||
            simulationStatistics == null)
        {
            Debug.LogError(
                "[SimulationResultsManager] Missing references.",
                this
            );

            enabled = false;
            return;
        }

        hasResult = false;
        finalResult = null;

        initialized = true;
    }

    public void GenerateResults()
    {
        if (!initialized ||
            !isActiveAndEnabled ||
            hasResult)
        {
            return;
        }

        SimulationState state =
            simulationManager.CurrentState;

        // Solo generar resultados en estados finales.

        if (state != SimulationState.Completed &&
            state != SimulationState.Failed)
        {
            return;
        }

        // Verificar que las estadisticas esten congeladas.

        if (!simulationStatistics.StatisticsFrozen)
        {
            Debug.LogError(
                "[SimulationResultsManager] " +
                "Statistics must be frozen before " +
                "generating results.",
                this
            );

            return;
        }

        // Crear una copia independiente de los datos.

        finalResult = new SimulationResult(
            simulationStatistics
        );

        hasResult = true;

        Debug.Log(
            $"[SimulationResultsManager] " +
            $"Results generated. " +
            $"State: {finalResult.FinalState}. " +
            $"Time: {finalResult.FormattedTime}.",
            this
        );

        // Notificar que los resultados estan disponibles.

        onResultsGenerated.Invoke();
    }

    [ContextMenu("Print Final Results")]
    private void PrintFinalResults()
    {
        if (!Application.isPlaying || !initialized)
            return;

        if (!hasResult || finalResult == null)
        {
            Debug.Log(
                "[SimulationResultsManager] " +
                "No final results available.",
                this
            );

            return;
        }

        Debug.Log(
            $"========== SIMULATION RESULTS ==========\n" +
            $"Final State: {finalResult.FinalState}\n" +
            $"Successful: {finalResult.IsSuccessful}\n" +
            $"Elapsed Time: {finalResult.FormattedTime}\n" +
            $"Exact Time: {finalResult.ElapsedTime:F2}s\n" +

            $"\n--- PLAYER ---\n" +
            $"Health: {finalResult.RemainingHealth:F1}" +
            $"/{finalResult.MaxHealth:F0}\n" +
            $"Health Percentage: " +
            $"{finalResult.HealthPercentage:F1}%\n" +
            $"Damage Received: " +
            $"{finalResult.DamageReceived:F1}\n" +
            $"Evacuated: {finalResult.PlayerEvacuated}\n" +
            $"Dead: {finalResult.PlayerDead}\n" +
            $"Safe Zone: {finalResult.ReachedSafeZone}\n" +

            $"\n--- NPC EVACUATION ---\n" +
            $"Total NPCs: {finalResult.TotalNPCs}\n" +
            $"Evacuated NPCs: {finalResult.EvacuatedNPCs}\n" +
            $"Non-Evacuated NPCs: " +
            $"{finalResult.NonEvacuatedNPCs}\n" +
            $"Idle NPCs: {finalResult.IdleNPCs}\n" +
            $"Reacting NPCs: {finalResult.ReactingNPCs}\n" +
            $"Evacuating NPCs: {finalResult.EvacuatingNPCs}\n" +
            $"Blocked NPCs: {finalResult.BlockedNPCs}\n" +
            $"Evacuation Percentage: " +
            $"{finalResult.EvacuationPercentage:F1}%\n" +

            $"\n--- FIRE ---\n" +
            $"Total Fire Sources: " +
            $"{finalResult.TotalFireSources}\n" +
            $"Active Fires: {finalResult.ActiveFires}\n" +
            $"Fires Extinguished: " +
            $"{finalResult.ExtinguishedFires}\n" +

            $"\n--- EQUIPMENT ---\n" +
            $"Total Extinguishers: " +
            $"{finalResult.TotalExtinguishers}\n" +
            $"Used Extinguishers: " +
            $"{finalResult.UsedExtinguishers}\n" +
            $"Empty Extinguishers: " +
            $"{finalResult.EmptyExtinguishers}\n" +
            $"Capacity Consumed: " +
            $"{finalResult.ConsumedCapacity:F1}\n" +
            $"Capacity Remaining: " +
            $"{finalResult.RemainingCapacity:F1}\n" +
            $"Capacity Consumed Percentage: " +
            $"{finalResult.CapacityConsumedPercentage:F2}%\n" +
            $"========================================",
            this
        );
    }
}

