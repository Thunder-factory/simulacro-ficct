
using UnityEngine;
using TMPro;

[DefaultExecutionOrder(100)]
public class SimulationTimerUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private SimulationManager simulationManager;

    [SerializeField]
    private TMP_Text stateLabel;

    [SerializeField]
    private TMP_Text timerValue;

    [Header("State Colors")]
    [SerializeField]
    private Color readyColor =
        new Color32(148, 163, 184, 255);

    [SerializeField]
    private Color normalColor =
        new Color32(34, 197, 94, 255);

    [SerializeField]
    private Color emergencyColor =
        new Color32(245, 158, 11, 255);

    [SerializeField]
    private Color completedColor =
        new Color32(34, 197, 94, 255);

    [SerializeField]
    private Color failedColor =
        new Color32(239, 68, 68, 255);

    private SimulationState lastState;
    private int lastDisplayedSeconds = -1;

    private bool stateInitialized;
    private bool initialized;

    private void Awake()
    {
        // Verificar las referencias de la interfaz.
        if (simulationManager == null ||
            stateLabel == null ||
            timerValue == null)
        {
            Debug.LogError(
                "[SimulationTimerUI] Missing references.",
                this
            );

            enabled = false;
            return;
        }

        initialized = true;
    }

    private void OnEnable()
    {
        // Forzar una actualizacion al habilitar.
        stateInitialized = false;
        lastDisplayedSeconds = -1;
    }

    private void LateUpdate()
    {
        if (!initialized)
            return;

        UpdateStateLabel();

        UpdateTimerValue();
    }

    private void UpdateStateLabel()
    {
        SimulationState currentState =
            simulationManager.CurrentState;

        // Actualizar solo cuando cambie el estado.
        if (stateInitialized &&
            lastState == currentState)
        {
            return;
        }

        lastState = currentState;
        stateInitialized = true;

        switch (currentState)
        {
            case SimulationState.Ready:

                stateLabel.text = "READY";
                stateLabel.color = readyColor;
                break;

            case SimulationState.Normal:

                stateLabel.text = "NORMAL";
                stateLabel.color = normalColor;
                break;

            case SimulationState.Emergency:

                stateLabel.text = "EMERGENCY";
                stateLabel.color = emergencyColor;
                break;

            case SimulationState.Completed:

                stateLabel.text = "EVACUATED";
                stateLabel.color = completedColor;
                break;

            case SimulationState.Failed:

                stateLabel.text = "FAILED";
                stateLabel.color = failedColor;
                break;
        }
    }

    private void UpdateTimerValue()
    {
        // Leer el tiempo del gestor principal.
        float elapsedTime =
            simulationManager.EmergencyElapsedTime;

        // Obtener los segundos completos.
        int totalSeconds = Mathf.FloorToInt(
            Mathf.Max(0f, elapsedTime)
        );

        // Evitar reconstruir el texto cada frame.
        if (totalSeconds == lastDisplayedSeconds)
            return;

        lastDisplayedSeconds = totalSeconds;

        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;

        // Mostrar el tiempo con formato MM:SS.
        timerValue.text =
            $"{minutes:00}:{seconds:00}";
    }
}

