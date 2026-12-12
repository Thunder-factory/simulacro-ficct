
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class EmergencyManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SimulationManager simulationManager;

    [Header("Settings")]
    [SerializeField] private bool autoStartEmergency = true;

    [SerializeField, Min(0f)]
    private float emergencyDelay = 10f;

    [Header("Events")]
    [SerializeField] private UnityEvent onEmergencyStarted = new UnityEvent();

    private void Start()
    {
        if (simulationManager == null)
        {
            Debug.LogError(
                "[Emergency] SimulationManager not assigned.",
                this
            );

            enabled = false;
            return;
        }

        if (autoStartEmergency)
        {
            StartCoroutine(EmergencyCountdown());
        }
    }

    private IEnumerator EmergencyCountdown()
    {
        yield return new WaitUntil(() =>
            simulationManager.CurrentState != SimulationState.Ready
        );

        if (simulationManager.CurrentState != SimulationState.Normal)
            yield break;

        Debug.Log(
            $"[Emergency] Emergency starts in {emergencyDelay} seconds.",
            this
        );

        yield return new WaitForSeconds(emergencyDelay);

        StartEmergency();
    }

    public void StartEmergency()
    {
        if (simulationManager == null)
            return;

        if (!simulationManager.TryBeginEmergency())
            return;

        Debug.Log("[Emergency] Emergency started!", this);

        onEmergencyStarted.Invoke();
    }

    private void OnDisable()
    {
        StopAllCoroutines();
    }

    [ContextMenu("Start Emergency Now")]
    private void TestEmergency()
    {
        if (Application.isPlaying)
        {
            StartEmergency();
        }
    }
}

