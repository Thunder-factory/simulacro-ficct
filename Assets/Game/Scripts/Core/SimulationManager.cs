
using UnityEngine;
using UnityEngine.Events;

public class SimulationManager : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private bool autoStart = true;

    [Header("Runtime State")]
    [SerializeField] private SimulationState currentState;
    [SerializeField] private float emergencyElapsedTime;

    [Header("Events")]
    [SerializeField] private UnityEvent onSimulationStarted = new UnityEvent();
    [SerializeField] private UnityEvent onSimulationCompleted = new UnityEvent();
    [SerializeField] private UnityEvent onSimulationFailed = new UnityEvent();

    public SimulationState CurrentState => currentState;
    public float EmergencyElapsedTime => emergencyElapsedTime;

    private void Awake()
    {
        currentState = SimulationState.Ready;
        emergencyElapsedTime = 0f;
    }

    private void Start()
    {
        if (autoStart)
        {
            StartSimulation();
        }
    }

    private void Update()
    {
        if (currentState == SimulationState.Emergency)
        {
            emergencyElapsedTime += Time.deltaTime;
        }
    }

    public void StartSimulation()
    {
        if (currentState != SimulationState.Ready)
            return;

        currentState = SimulationState.Normal;

        Debug.Log("[Simulation] Normal activity started.", this);

        onSimulationStarted.Invoke();
    }

    public bool TryBeginEmergency()
    {
        if (currentState != SimulationState.Normal)
            return false;

        emergencyElapsedTime = 0f;
        currentState = SimulationState.Emergency;

        Debug.Log("[Simulation] State: Emergency", this);

        return true;
    }

    public void CompleteSimulation()
    {
        if (currentState != SimulationState.Emergency)
            return;

        currentState = SimulationState.Completed;

        Debug.Log(
            $"[Simulation] Completed in {emergencyElapsedTime:F2} seconds.",
            this
        );

        onSimulationCompleted.Invoke();
    }

    public void FailSimulation()
    {
        if (currentState != SimulationState.Emergency)
            return;

        currentState = SimulationState.Failed;

        Debug.Log(
            $"[Simulation] Failed after {emergencyElapsedTime:F2} seconds.",
            this
        );

        onSimulationFailed.Invoke();
    }

    [ContextMenu("Test Complete Simulation")]
    private void TestCompleteSimulation()
    {
        if (Application.isPlaying)
        {
            CompleteSimulation();
        }
    }

    [ContextMenu("Test Fail Simulation")]
    private void TestFailSimulation()
    {
        if (Application.isPlaying)
        {
            FailSimulation();
        }
    }
}

