
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class NPCEvacuation : MonoBehaviour
{
    [Header("Destination Settings")]
    [SerializeField] private SafeZone targetSafeZone;

    [SerializeField, Min(0)]
    private int arrivalPointIndex = 0;

    [Header("Reaction Settings")]
    [SerializeField, Min(0f)]
    private float minReactionTime = 0.5f;

    [SerializeField, Min(0f)]
    private float maxReactionTime = 2.5f;

    [Header("Navigation Settings")]
    [SerializeField, Min(0.1f)]
    private float evacuationSpeed = 3.2f;

    [SerializeField, Min(0.01f)]
    private float arrivalTolerance = 0.3f;

    [Header("Crowd Settings")]
    [SerializeField, Min(0f)]
    private float speedVariation = 0.4f;

    [SerializeField, Range(0, 99)]
    private int minAvoidancePriority = 40;

    [SerializeField, Range(0, 99)]
    private int maxAvoidancePriority = 60;

    [SerializeField, Min(0f)]
    private float repathVariation = 0.5f;

    [Header("Recovery Settings")]
    [SerializeField, Min(0.1f)]
    private float stuckDetectionTime = 4f;

    [SerializeField, Min(0.01f)]
    private float minimumMovementDistance = 0.1f;

    [SerializeField, Min(0.1f)]
    private float repathInterval = 1f;

    [Header("Runtime State")]
    [SerializeField]
    private NPCState currentState = NPCState.Idle;

    [SerializeField] private float reactionTimeRemaining;
    [SerializeField] private float stuckTimer;
    [SerializeField] private float repathTimer;
    [SerializeField] private float evacuationElapsedTime;
    [SerializeField] private int repathAttempts;
    [SerializeField] private Vector3 currentDestination;
    [SerializeField] private string blockedReason;

    [SerializeField] private float individualSpeed;
    [SerializeField] private int individualPriority;

    private NavMeshAgent agent;
    private NavMeshPath evacuationPath;
    private Vector3 lastMovementPosition;
    private bool initialized;

    public NPCState CurrentState => currentState;

    public bool IsEvacuated =>
        currentState == NPCState.Evacuated;

    public bool IsBlocked =>
        currentState == NPCState.Blocked;

    public float EvacuationElapsedTime =>
        evacuationElapsedTime;

    public SafeZone TargetSafeZone => targetSafeZone;

    public int ArrivalPointIndex => arrivalPointIndex;

    private bool IsAgentReady =>
        agent != null &&
        agent.isActiveAndEnabled &&
        agent.isOnNavMesh;

    public float IndividualSpeed => individualSpeed;
    public int IndividualPriority => individualPriority;

    public int RepathAttempts => repathAttempts;

    private void Awake()
    {
        // Obtener el agente de navegacion.
        agent = GetComponent<NavMeshAgent>();

        evacuationPath = new NavMeshPath();

        currentState = NPCState.Idle;

        reactionTimeRemaining = 0f;
        stuckTimer = 0f;
        repathTimer = 0f;
        evacuationElapsedTime = 0f;
        repathAttempts = 0;
        currentDestination = Vector3.zero;
        blockedReason = string.Empty;

        // Configurar las caracteristicas individuales.
        ConfigureCrowdProfile();

        initialized = true;
    }

    private void Start()
    {
        // Mantener al NPC inmovil al iniciar la escena.
        if (!IsAgentReady)
        {
            Debug.LogWarning(
                $"[NPCEvacuation] {name} is not on NavMesh.",
                this
            );

            return;
        }

        agent.speed = individualSpeed;

        StopNavigation();
    }

    private void Update()
    {
        if (!initialized)
            return;

        // Registrar el tiempo individual de evacuacion.
        if (currentState == NPCState.Reacting ||
            currentState == NPCState.Evacuating ||
            currentState == NPCState.Blocked)
        {
            evacuationElapsedTime += Time.deltaTime;
        }

        // Ejecutar el comportamiento del estado actual.
        switch (currentState)
        {
            case NPCState.Idle:
                break;

            case NPCState.Reacting:
                UpdateReaction();
                break;

            case NPCState.Evacuating:
                UpdateEvacuation();
                break;

            case NPCState.Evacuated:
                break;

            case NPCState.Blocked:
                UpdateBlocked();
                break;
        }
    }

    public void AssignDestination(
        SafeZone safeZone,
        int pointIndex)
    {
        // No modificar el destino durante una evacuacion.
        if (currentState != NPCState.Idle)
            return;

        targetSafeZone = safeZone;
        arrivalPointIndex = pointIndex;
    }

    public void StartEvacuation()
    {
        // Evitar iniciar varias veces la evacuacion.
        if (!initialized ||
            !isActiveAndEnabled ||
            currentState != NPCState.Idle)
            return;

        evacuationElapsedTime = 0f;
        repathAttempts = 0;
        blockedReason = string.Empty;

        StopNavigation();

        // Generar un tiempo de reaccion individual.
        float minTime = Mathf.Max(0f, minReactionTime);

        float maxTime = Mathf.Max(
            minTime,
            maxReactionTime
        );

        reactionTimeRemaining = Random.Range(
            minTime,
            maxTime
        );

        ChangeState(NPCState.Reacting);
    }

    private void UpdateReaction()
    {
        reactionTimeRemaining = Mathf.Max(
            0f,
            reactionTimeRemaining - Time.deltaTime
        );

        if (reactionTimeRemaining > 0f)
            return;

        BeginNavigation();
    }

    private void BeginNavigation()
    {
        // Comprobar que el agente pueda navegar.
        if (!IsAgentReady)
        {
            EnterBlocked("Agent is not on NavMesh.");
            return;
        }

        // Comprobar la zona segura asignada.
        if (targetSafeZone == null ||
            !targetSafeZone.IsAvailable)
        {
            EnterBlocked("Safe zone unavailable.");
            return;
        }

        // Obtener una posicion valida sobre el NavMesh.
        if (!targetSafeZone.TryGetArrivalPoint(
            arrivalPointIndex,
            out Vector3 destination))
        {
            EnterBlocked("Invalid arrival point.");
            return;
        }

        currentDestination = destination;

        agent.speed = individualSpeed;

        // Comprobar que exista una ruta completa.
        evacuationPath.ClearCorners();

        bool pathFound = agent.CalculatePath(
            currentDestination,
            evacuationPath
        );

        if (!pathFound ||
            evacuationPath.status !=
                NavMeshPathStatus.PathComplete)
        {
            EnterBlocked("Complete path not found.");
            return;
        }

        // Asignar al agente la ruta previamente validada.
        if (!agent.SetPath(evacuationPath))
        {
            EnterBlocked("Path assignment failed.");
            return;
        }

        agent.isStopped = false;

        stuckTimer = 0f;
        repathTimer = 0f;
        blockedReason = string.Empty;

        lastMovementPosition = transform.position;

        ChangeState(NPCState.Evacuating);
    }

    private void UpdateEvacuation()
    {
        if (!IsAgentReady)
        {
            EnterBlocked("Agent lost NavMesh.");
            return;
        }

        if (targetSafeZone == null ||
            !targetSafeZone.IsAvailable)
        {
            EnterBlocked("Safe zone unavailable.");
            return;
        }

        // Esperar mientras se calcula una nueva ruta.
        if (agent.pathPending)
            return;

        // Comprobar la llegada antes de revisar hasPath.
        if (HasReachedDestination())
        {
            CompleteEvacuation();
            return;
        }

        // Detectar rutas invalidas o incompletas.
        if (!agent.hasPath ||
            agent.pathStatus !=
                NavMeshPathStatus.PathComplete ||
            agent.isPathStale)
        {
            EnterBlocked("Navigation path invalid.");
            return;
        }

        UpdateStuckDetection();
    }

    private bool HasReachedDestination()
    {
        // Comprobar la distancia real al destino.
        float distance = Vector3.Distance(
            transform.position,
            currentDestination
        );

        float tolerance = Mathf.Max(
            arrivalTolerance,
            agent.stoppingDistance
        );

        if (distance > tolerance)
            return false;

        // Comprobar la distancia restante de la ruta.
        if (agent.hasPath)
        {
            float remainingDistance =
                agent.remainingDistance;

            if (float.IsInfinity(remainingDistance) ||
                float.IsNaN(remainingDistance) ||
                remainingDistance > tolerance)
                return false;
        }

        // Confirmar que el NPC este dentro de la zona.
        // Se utiliza una posicion ligeramente elevada.
        return targetSafeZone.ContainsPosition(
            transform.position + Vector3.up * 0.1f
        );
    }

    private void UpdateStuckDetection()
    {
        // Medir el desplazamiento real del NPC.
        float movement = Vector3.Distance(
            transform.position,
            lastMovementPosition
        );

        if (movement >= minimumMovementDistance)
        {
            lastMovementPosition = transform.position;
            stuckTimer = 0f;
            return;
        }

        stuckTimer += Time.deltaTime;

        if (stuckTimer >= stuckDetectionTime)
        {
            EnterBlocked("NPC is not moving.");
        }
    }

    private void EnterBlocked(string reason)
    {
        StopNavigation();

        blockedReason = reason;

        // Introducir una pequena variacion entre reintentos.
        repathTimer = Mathf.Max(0.1f, repathInterval)
            + Random.Range(
                0f,
                Mathf.Max(0f, repathVariation)
            );

        stuckTimer = 0f;

        ChangeState(NPCState.Blocked);
    }

    private void UpdateBlocked()
    {
        // Esperar antes de intentar recuperar la ruta.
        repathTimer = Mathf.Max(
            0f,
            repathTimer - Time.deltaTime
        );

        if (repathTimer > 0f)
            return;

        repathAttempts++;

        BeginNavigation();
    }

    private void CompleteEvacuation()
    {
        StopNavigation();

        reactionTimeRemaining = 0f;
        stuckTimer = 0f;
        repathTimer = 0f;
        blockedReason = string.Empty;

        ChangeState(NPCState.Evacuated);

        Debug.Log(
            $"[NPCEvacuation] {name} evacuated in " +
            $"{evacuationElapsedTime:F2} seconds.",
            this
        );
    }

    private void StopNavigation()
    {
        // Evitar operaciones sobre agentes fuera del NavMesh.
        if (!IsAgentReady)
            return;

        agent.isStopped = true;
        agent.ResetPath();
    }

    private void ChangeState(NPCState newState)
    {
        // Evitar mensajes repetidos para el mismo estado.
        if (currentState == newState)
            return;

        NPCState previousState = currentState;

        currentState = newState;

        string reason = newState == NPCState.Blocked
            ? $" Reason: {blockedReason}"
            : string.Empty;

        Debug.Log(
            $"[NPCEvacuation] {name}: " +
            $"{previousState} -> {currentState}.{reason}",
            this
        );
    }

    public void ResetEvacuation()
    {
        if (!initialized)
            return;

        StopNavigation();

        reactionTimeRemaining = 0f;
        stuckTimer = 0f;
        repathTimer = 0f;
        evacuationElapsedTime = 0f;
        repathAttempts = 0;
        currentDestination = Vector3.zero;
        blockedReason = string.Empty;

        ChangeState(NPCState.Idle);
    }

    private void OnDisable()
    {
        ResetEvacuation();
    }

    [ContextMenu("Test Start Evacuation")]
    private void TestStartEvacuation()
    {
        if (Application.isPlaying)
        {
            StartEvacuation();
        }
    }

    [ContextMenu("Test Reset Evacuation")]
    private void TestResetEvacuation()
    {
        if (Application.isPlaying)
        {
            ResetEvacuation();
        }
    }


    private void ConfigureCrowdProfile()
    {
        // Calcular el rango de velocidad individual.
        float variation = Mathf.Max(0f, speedVariation);

        float minSpeed = Mathf.Max(
            0.1f,
            evacuationSpeed - variation
        );

        float maxSpeed = Mathf.Max(
            minSpeed,
            evacuationSpeed + variation
        );

        // Asignar una velocidad diferente a cada NPC.
        individualSpeed = Random.Range(
            minSpeed,
            maxSpeed
        );

        // Validar el rango de prioridades.
        int minPriority = Mathf.Clamp(
            minAvoidancePriority,
            0,
            99
        );

        int maxPriority = Mathf.Clamp(
            maxAvoidancePriority,
            minPriority,
            99
        );

        // Asignar una prioridad individual de evasion.
        individualPriority = Random.Range(
            minPriority,
            maxPriority + 1
        );

        // Configurar el agente de navegacion.
        agent.speed = individualSpeed;
        agent.avoidancePriority = individualPriority;
    }

}
