
using UnityEngine;

public class SimulationEndHandler : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private SimulationManager simulationManager;

    [SerializeField]
    private FirstPersonController playerController;

    [SerializeField]
    private PlayerInteraction playerInteraction;

    [SerializeField]
    private PlayerEquipment playerEquipment;

    [Header("Runtime State")]
    [SerializeField]
    private bool endHandled;

    [SerializeField]
    private SimulationState finalState =
        SimulationState.Ready;

    private bool initialized;

    public bool EndHandled => endHandled;

    public SimulationState FinalState => finalState;

    private void Awake()
    {
        // Verificar las referencias necesarias.
        if (simulationManager == null ||
            playerController == null ||
            playerInteraction == null ||
            playerEquipment == null)
        {
            Debug.LogError(
                "[SimulationEndHandler] Missing references.",
                this
            );

            enabled = false;
            return;
        }

        endHandled = false;
        finalState = SimulationState.Ready;

        initialized = true;
    }

    public void HandleSimulationEnd()
    {
        if (!initialized || endHandled)
            return;

        SimulationState currentState =
            simulationManager.CurrentState;

        // Solo procesar estados finales.
        if (currentState != SimulationState.Completed &&
            currentState != SimulationState.Failed)
        {
            return;
        }

        // Evitar procesar la finalizacion dos veces.
        endHandled = true;
        finalState = currentState;

        DisablePlayerControls();

        ReleaseCursor();

        Debug.Log(
            $"[SimulationEndHandler] " +
            $"Simulation ended: {finalState}.",
            this
        );
    }

    private void DisablePlayerControls()
    {
        // Detener el extintor antes de bloquear
        // los controles del jugador.
        FireExtinguisher equippedExtinguisher =
            playerEquipment.EquippedExtinguisher;

        if (equippedExtinguisher != null)
        {
            equippedExtinguisher.StopSpraying();
        }

        // Deshabilitar las acciones de equipamiento.
        playerEquipment.enabled = false;

        // Bloquear las interacciones.
        playerInteraction.enabled = false;

        // Bloquear movimiento y rotacion de camara.
        playerController.enabled = false;
    }

    private void ReleaseCursor()
    {
        // Preparar el cursor para la pantalla
        // de resultados de la simulacion.
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}

