
using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SimulationSceneController : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private SimulationResultsManager resultsManager;

    [SerializeField]
    private Button restartButton;

    [SerializeField]
    private Button quitButton;

    [Header("Runtime State")]
    [SerializeField]
    private bool isTransitioning;

    private bool initialized;

    public bool IsTransitioning => isTransitioning;

    private void Awake()
    {
        // Verificar las referencias necesarias.
        if (resultsManager == null ||
            restartButton == null ||
            quitButton == null ||
            restartButton == quitButton)
        {
            Debug.LogError(
                "[SimulationSceneController] " +
                "Missing or invalid references.",
                this
            );

            enabled = false;
            return;
        }

        isTransitioning = false;

        SetButtonsInteractable(true);

        initialized = true;
    }

    public void RestartSimulation()
    {
        // Evitar reinicios duplicados o prematuros.
        if (!CanExecuteAction())
            return;

        // Obtener la escena actualmente activa.
        Scene activeScene =
            SceneManager.GetActiveScene();

        int sceneIndex = activeScene.buildIndex;

        // Verificar que la escena este registrada.
        if (sceneIndex < 0 ||
            sceneIndex >= SceneManager.sceneCountInBuildSettings)
        {
            Debug.LogError(
                "[SimulationSceneController] " +
                $"Scene '{activeScene.name}' is not " +
                "included in the active scene list.",
                this
            );

            return;
        }

        BeginTransition();

        // Garantizar una nueva simulacion sin pausa.
        Time.timeScale = 1f;

        Debug.Log(
            "[SimulationSceneController] " +
            $"Restarting scene: {activeScene.name}.",
            this
        );

        try
        {
            // Recargar la escena de forma asincrona.
            AsyncOperation loadOperation =
                SceneManager.LoadSceneAsync(
                    sceneIndex,
                    LoadSceneMode.Single
                );

            if (loadOperation == null)
            {
                CancelTransition(
                    "Scene loading could not be started."
                );
            }
        }
        catch (Exception exception)
        {
            CancelTransition(exception.Message);
        }
    }

    public void QuitSimulation()
    {
        // Evitar solicitudes duplicadas.
        if (!CanExecuteAction())
            return;

        BeginTransition();

        // Restablecer el estado global antes de salir.
        Time.timeScale = 1f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Debug.Log(
            "[SimulationSceneController] " +
            "Quitting simulation.",
            this
        );

        // Diferenciar el editor de una aplicacion compilada.
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private bool CanExecuteAction()
    {
        return initialized &&
               isActiveAndEnabled &&
               !isTransitioning &&
               resultsManager.HasResult;
    }

    private void BeginTransition()
    {
        // Bloquear nuevas solicitudes.
        isTransitioning = true;

        SetButtonsInteractable(false);
    }

    private void CancelTransition(string reason)
    {
        // Recuperar los botones si ocurre un error.
        isTransitioning = false;

        SetButtonsInteractable(true);

        Debug.LogError(
            "[SimulationSceneController] " +
            $"Transition failed: {reason}",
            this
        );
    }

    private void SetButtonsInteractable(bool value)
    {
        restartButton.interactable = value;
        quitButton.interactable = value;
    }
}

