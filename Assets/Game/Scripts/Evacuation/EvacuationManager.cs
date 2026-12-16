
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EvacuationManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform charactersContainer;
    [SerializeField] private Transform safeZonesContainer;

    [Header("Assignment Settings")]
    [SerializeField] private bool prioritizeBackPoints = true;

    [Header("Runtime State")]
    [SerializeField] private bool systemActive;
    [SerializeField] private int totalNPCs;
    [SerializeField] private int totalSafeZones;
    [SerializeField] private int totalArrivalPoints;
    [SerializeField] private int assignedNPCs;
    [SerializeField] private int unassignedNPCs;
    [SerializeField] private int availableArrivalPoints;

    private NPCEvacuation[] registeredNPCs;
    private SafeZone[] registeredSafeZones;

    private readonly List<ArrivalSlot> arrivalSlots =
        new List<ArrivalSlot>();

    private NavMeshPath validationPath;
    private bool initialized;

    public bool SystemActive => systemActive;
    public int TotalNPCs => totalNPCs;
    public int AssignedNPCs => assignedNPCs;
    public int UnassignedNPCs => unassignedNPCs;

    public int RegisteredNPCCount =>
    registeredNPCs != null
        ? registeredNPCs.Length
        : 0;

    public NPCEvacuation GetRegisteredNPC(int index)
    {
        if (registeredNPCs == null ||
            index < 0 ||
            index >= registeredNPCs.Length)
        {
            return null;
        }

        return registeredNPCs[index];
    }

    // Representar un destino individual de evacuacion.
    private class ArrivalSlot
    {
        public SafeZone safeZone;
        public int pointIndex;
        public Vector3 position;
        public bool reserved;

        public ArrivalSlot(
            SafeZone zone,
            int index,
            Vector3 destination)
        {
            safeZone = zone;
            pointIndex = index;
            position = destination;
            reserved = false;
        }
    }

    private void Awake()
    {
        // Validar los contenedores de la escena.
        if (charactersContainer == null ||
            safeZonesContainer == null)
        {
            Debug.LogError(
                "[EvacuationManager] Missing references.",
                this
            );

            enabled = false;
            return;
        }

        validationPath = new NavMeshPath();

        systemActive = false;
        assignedNPCs = 0;
        unassignedNPCs = 0;

        initialized = true;
    }

    private void Start()
    {
        if (!initialized)
            return;

        RegisterNPCs();
        RegisterSafeZones();
        BuildArrivalSlots();
    }

    private void RegisterNPCs()
    {
        // Registrar personajes activos con NPCEvacuation.
        NPCEvacuation[] foundNPCs =
            charactersContainer
                .GetComponentsInChildren<NPCEvacuation>();

        List<NPCEvacuation> activeNPCs =
            new List<NPCEvacuation>();

        foreach (NPCEvacuation npc in foundNPCs)
        {
            if (npc != null && npc.isActiveAndEnabled)
            {
                activeNPCs.Add(npc);
            }
        }

        registeredNPCs = activeNPCs.ToArray();

        totalNPCs = registeredNPCs.Length;
        unassignedNPCs = totalNPCs;

        Debug.Log(
            $"[EvacuationManager] Registered NPCs: {totalNPCs}.",
            this
        );
    }

    private void RegisterSafeZones()
    {
        // Registrar las zonas seguras disponibles.
        SafeZone[] foundZones =
            safeZonesContainer
                .GetComponentsInChildren<SafeZone>();

        List<SafeZone> activeZones =
            new List<SafeZone>();

        foreach (SafeZone zone in foundZones)
        {
            if (zone != null && zone.IsAvailable)
            {
                activeZones.Add(zone);
            }
        }

        registeredSafeZones = activeZones.ToArray();

        totalSafeZones = registeredSafeZones.Length;

        Debug.Log(
            $"[EvacuationManager] Registered safe zones: " +
            $"{totalSafeZones}.",
            this
        );
    }

    private void BuildArrivalSlots()
    {
        // Reconstruir la lista de destinos disponibles.
        arrivalSlots.Clear();

        foreach (SafeZone zone in registeredSafeZones)
        {
            int pointCount = zone.TotalArrivalPoints;

            for (int i = 0; i < pointCount; i++)
            {
                int index = prioritizeBackPoints
                    ? pointCount - 1 - i
                    : i;

                if (!zone.TryGetArrivalPoint(
                    index,
                    out Vector3 position))
                    continue;

                // Evitar registrar dos posiciones coincidentes.
                if (IsDuplicatePosition(position))
                    continue;

                arrivalSlots.Add(
                    new ArrivalSlot(
                        zone,
                        index,
                        position
                    )
                );
            }
        }

        totalArrivalPoints = arrivalSlots.Count;
        availableArrivalPoints = totalArrivalPoints;

        Debug.Log(
            $"[EvacuationManager] Available arrival points: " +
            $"{totalArrivalPoints}.",
            this
        );
    }

    private bool IsDuplicatePosition(Vector3 position)
    {
        foreach (ArrivalSlot slot in arrivalSlots)
        {
            if (Vector3.Distance(
                slot.position,
                position) < 0.1f)
            {
                return true;
            }
        }

        return false;
    }

    public void StartEvacuationSystem()
    {
        // Evitar iniciar el sistema varias veces.
        if (!initialized ||
            !isActiveAndEnabled ||
            systemActive)
            return;

        RegisterNPCs();
        RegisterSafeZones();
        BuildArrivalSlots();

        assignedNPCs = 0;
        unassignedNPCs = totalNPCs;

        if (totalNPCs == 0 || totalArrivalPoints == 0)
        {
            Debug.LogWarning(
                "[EvacuationManager] No NPCs or valid destinations.",
                this
            );

            return;
        }

        // Todos los NPC deben comenzar desde Idle.
        foreach (NPCEvacuation npc in registeredNPCs)
        {
            if (npc.CurrentState != NPCState.Idle)
            {
                Debug.LogWarning(
                    "[EvacuationManager] All NPCs must be Idle.",
                    this
                );

                return;
            }
        }

        systemActive = true;

        Debug.Log(
            "[EvacuationManager] Evacuation system started.",
            this
        );

        // Asignar destinos independientes.
        foreach (NPCEvacuation npc in registeredNPCs)
        {
            // Limpiar cualquier asignacion manual anterior.
            npc.AssignDestination(null, 0);

            if (TryAssignDestination(npc))
            {
                assignedNPCs++;
            }
            else
            {
                Debug.LogWarning(
                    $"[EvacuationManager] No available destination " +
                    $"for {npc.name}.",
                    npc
                );
            }
        }

        unassignedNPCs = totalNPCs - assignedNPCs;

        availableArrivalPoints =
            totalArrivalPoints - assignedNPCs;

        // Iniciar solamente NPC con destino asignado.
        foreach (NPCEvacuation npc in registeredNPCs)
        {
            if (npc.TargetSafeZone != null)
            {
                npc.StartEvacuation();
            }
        }

        Debug.Log(
            $"[EvacuationManager] Assigned: " +
            $"{assignedNPCs}/{totalNPCs} NPCs.",
            this
        );
    }

    private bool TryAssignDestination(NPCEvacuation npc)
    {
        NavMeshAgent agent =
            npc.GetComponent<NavMeshAgent>();

        // Verificar que el personaje pueda navegar.
        if (agent == null ||
            !agent.isActiveAndEnabled ||
            !agent.isOnNavMesh)
            return false;

        foreach (ArrivalSlot slot in arrivalSlots)
        {
            if (slot.reserved)
                continue;

            if (!slot.safeZone.IsAvailable)
                continue;

            validationPath.ClearCorners();

            bool pathFound = agent.CalculatePath(
                slot.position,
                validationPath
            );

            // Aceptar solamente rutas completas.
            if (!pathFound ||
                validationPath.status !=
                    NavMeshPathStatus.PathComplete)
                continue;

            // Reservar el punto para este personaje.
            npc.AssignDestination(
                slot.safeZone,
                slot.pointIndex
            );

            slot.reserved = true;

            Debug.Log(
                $"[EvacuationManager] {npc.name} assigned to " +
                $"{slot.safeZone.name}, " +
                $"ArrivalPoint_{slot.pointIndex + 1:D2}.",
                npc
            );

            return true;
        }

        return false;
    }

    public void ResetEvacuationSystem()
    {
        if (!initialized)
            return;

        systemActive = false;

        if (registeredNPCs != null)
        {
            foreach (NPCEvacuation npc in registeredNPCs)
            {
                if (npc == null)
                    continue;

                npc.ResetEvacuation();
                npc.AssignDestination(null, 0);
            }
        }

        foreach (ArrivalSlot slot in arrivalSlots)
        {
            slot.reserved = false;
        }

        assignedNPCs = 0;
        unassignedNPCs = totalNPCs;
        availableArrivalPoints = totalArrivalPoints;

        Debug.Log(
            "[EvacuationManager] Evacuation system reset.",
            this
        );
    }

    private void OnDisable()
    {
        if (initialized && systemActive)
        {
            ResetEvacuationSystem();
        }
    }

    [ContextMenu("Test Start Evacuation System")]
    private void TestStartEvacuationSystem()
    {
        if (Application.isPlaying)
        {
            StartEvacuationSystem();
        }
    }

    [ContextMenu("Test Reset Evacuation System")]
    private void TestResetEvacuationSystem()
    {
        if (Application.isPlaying)
        {
            ResetEvacuationSystem();
        }
    }
}

