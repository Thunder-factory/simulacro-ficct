
using UnityEngine;

[RequireComponent(typeof(EvacuationManager))]
public class EvacuationStatistics : MonoBehaviour
{
    [Header("Population")]
    [SerializeField] private int totalNPCs;
    [SerializeField] private int assignedNPCs;
    [SerializeField] private int unassignedNPCs;

    [Header("NPC States")]
    [SerializeField] private int idleNPCs;
    [SerializeField] private int reactingNPCs;
    [SerializeField] private int evacuatingNPCs;
    [SerializeField] private int evacuatedNPCs;
    [SerializeField] private int blockedNPCs;
    [SerializeField] private int inactiveNPCs;

    [Header("Evacuation Progress")]
    [SerializeField, Range(0f, 100f)]
    private float evacuationProgress;

    [SerializeField] private bool allNPCsEvacuated;

    [Header("Time Statistics")]
    [SerializeField] private float fastestEvacuationTime;
    [SerializeField] private float slowestEvacuationTime;
    [SerializeField] private float averageEvacuationTime;
    [SerializeField] private float totalEvacuationTime;

    [Header("Navigation Statistics")]
    [SerializeField] private int totalRepathAttempts;

    private EvacuationManager evacuationManager;
    private bool completionLogged;

    public int TotalNPCs => totalNPCs;
    public int AssignedNPCs => assignedNPCs;
    public int UnassignedNPCs => unassignedNPCs;

    public int IdleNPCs => idleNPCs;
    public int ReactingNPCs => reactingNPCs;
    public int EvacuatingNPCs => evacuatingNPCs;
    public int EvacuatedNPCs => evacuatedNPCs;
    public int BlockedNPCs => blockedNPCs;
    public int InactiveNPCs => inactiveNPCs;

    public float EvacuationProgress => evacuationProgress;

    public bool AllNPCsEvacuated => allNPCsEvacuated;

    public float FastestEvacuationTime =>
        fastestEvacuationTime;

    public float SlowestEvacuationTime =>
        slowestEvacuationTime;

    public float AverageEvacuationTime =>
        averageEvacuationTime;

    public float TotalEvacuationTime =>
        totalEvacuationTime;

    public int TotalRepathAttempts =>
        totalRepathAttempts;

    private void Awake()
    {
        // Obtener el gestor de evacuacion.
        evacuationManager =
            GetComponent<EvacuationManager>();

        ResetStatistics();
    }

    private void LateUpdate()
    {
        // Actualizar los datos despues del comportamiento
        // individual de los NPC.
        UpdateStatistics();
    }

    private void UpdateStatistics()
    {
        totalNPCs =
            evacuationManager.RegisteredNPCCount;

        assignedNPCs =
            evacuationManager.AssignedNPCs;

        unassignedNPCs =
            evacuationManager.UnassignedNPCs;

        ResetStateCounters();

        float accumulatedTime = 0f;
        float fastestTime = float.PositiveInfinity;
        float slowestTime = 0f;

        // Recorrer los NPC registrados por el gestor.
        for (int i = 0; i < totalNPCs; i++)
        {
            NPCEvacuation npc =
                evacuationManager.GetRegisteredNPC(i);

            // Contabilizar referencias perdidas
            // o personajes desactivados.
            if (npc == null || !npc.isActiveAndEnabled)
            {
                inactiveNPCs++;
                continue;
            }

            totalRepathAttempts += npc.RepathAttempts;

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

                case NPCState.Blocked:
                    blockedNPCs++;
                    break;

                case NPCState.Evacuated:
                    evacuatedNPCs++;

                    float evacuationTime =
                        npc.EvacuationElapsedTime;

                    accumulatedTime += evacuationTime;

                    fastestTime = Mathf.Min(
                        fastestTime,
                        evacuationTime
                    );

                    slowestTime = Mathf.Max(
                        slowestTime,
                        evacuationTime
                    );

                    break;
            }
        }

        // Calcular el progreso y las estadisticas.
        UpdateProgress();

        if (evacuatedNPCs > 0)
        {
            fastestEvacuationTime = fastestTime;
            slowestEvacuationTime = slowestTime;

            averageEvacuationTime =
                accumulatedTime / evacuatedNPCs;
        }
        else
        {
            fastestEvacuationTime = 0f;
            slowestEvacuationTime = 0f;
            averageEvacuationTime = 0f;
        }

        UpdateCollectiveTimer();

        CheckEvacuationCompletion();
    }

    private void ResetStateCounters()
    {
        idleNPCs = 0;
        reactingNPCs = 0;
        evacuatingNPCs = 0;
        evacuatedNPCs = 0;
        blockedNPCs = 0;
        inactiveNPCs = 0;

        totalRepathAttempts = 0;
    }

    private void UpdateProgress()
    {
        if (totalNPCs <= 0)
        {
            evacuationProgress = 0f;
            allNPCsEvacuated = false;
            return;
        }

        evacuationProgress =
            (float)evacuatedNPCs / totalNPCs * 100f;

        allNPCsEvacuated =
            evacuatedNPCs == totalNPCs;
    }

    private void UpdateCollectiveTimer()
    {
        // Reiniciar el cronometro si el gestor
        // no se encuentra activo.
        if (!evacuationManager.SystemActive)
        {
            totalEvacuationTime = 0f;
            completionLogged = false;
            return;
        }

        // El tiempo colectivo termina cuando todos
        // los personajes han evacuado.
        if (!allNPCsEvacuated && !completionLogged)
        {
            totalEvacuationTime += Time.deltaTime;
        }
    }

    private void CheckEvacuationCompletion()
    {
        if (!evacuationManager.SystemActive ||
            !allNPCsEvacuated ||
            completionLogged)
        {
            return;
        }

        completionLogged = true;

        // Utilizar el mayor tiempo individual para
        // registrar la finalizacion colectiva.
        totalEvacuationTime = Mathf.Max(
            totalEvacuationTime,
            slowestEvacuationTime
        );

        Debug.Log(
            $"[EvacuationStatistics] All NPCs evacuated. " +
            $"{evacuatedNPCs}/{totalNPCs}.",
            this
        );

        PrintStatistics();
    }

    private void ResetStatistics()
    {
        totalNPCs = 0;
        assignedNPCs = 0;
        unassignedNPCs = 0;

        ResetStateCounters();

        evacuationProgress = 0f;
        allNPCsEvacuated = false;

        fastestEvacuationTime = 0f;
        slowestEvacuationTime = 0f;
        averageEvacuationTime = 0f;
        totalEvacuationTime = 0f;

        completionLogged = false;
    }

    public void PrintStatistics()
    {
        Debug.Log(
            "[EvacuationStatistics]\n" +
            $"Total NPCs: {totalNPCs}\n" +
            $"Assigned NPCs: {assignedNPCs}\n" +
            $"Unassigned NPCs: {unassignedNPCs}\n" +
            $"Idle: {idleNPCs}\n" +
            $"Reacting: {reactingNPCs}\n" +
            $"Evacuating: {evacuatingNPCs}\n" +
            $"Evacuated: {evacuatedNPCs}\n" +
            $"Blocked: {blockedNPCs}\n" +
            $"Inactive: {inactiveNPCs}\n" +
            $"Progress: {evacuationProgress:F2}%\n" +
            $"Fastest Time: {fastestEvacuationTime:F2}s\n" +
            $"Slowest Time: {slowestEvacuationTime:F2}s\n" +
            $"Average Time: {averageEvacuationTime:F2}s\n" +
            $"Total Time: {totalEvacuationTime:F2}s\n" +
            $"Repath Attempts: {totalRepathAttempts}",
            this
        );
    }

    [ContextMenu("Test Print Statistics")]
    private void TestPrintStatistics()
    {
        if (Application.isPlaying)
        {
            PrintStatistics();
        }
    }
}

