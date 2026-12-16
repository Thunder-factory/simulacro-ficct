
using UnityEngine;
using TMPro;

public class ResultsUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private SimulationResultsManager resultsManager;

    [SerializeField]
    private GameObject hudCanvas;

    [SerializeField]
    private GameObject resultsCanvas;

    [Header("Header")]
    [SerializeField]
    private TMP_Text resultTitle;

    [SerializeField]
    private TMP_Text resultDescription;

    [Header("Player Results")]
    [SerializeField]
    private TMP_Text timeValue;

    [SerializeField]
    private TMP_Text healthValue;

    [SerializeField]
    private TMP_Text damageValue;

    [SerializeField]
    private TMP_Text safeZoneValue;

    [Header("NPC Results")]
    [SerializeField]
    private TMP_Text evacuatedValue;

    [SerializeField]
    private TMP_Text percentageValue;

    [SerializeField]
    private TMP_Text evacuatedLabel;

    [SerializeField]
    private TMP_Text remainingLabel;

    [SerializeField]
    private RectTransform progressFill;

    [Header("Fire and Equipment Results")]
    [SerializeField]
    private TMP_Text extinguishedFiresValue;

    [SerializeField]
    private TMP_Text activeFiresValue;

    [SerializeField]
    private TMP_Text usedExtinguishersValue;

    [SerializeField]
    private TMP_Text emptyExtinguishersValue;

    [Header("State Colors")]
    [SerializeField]
    private Color successColor =
        new Color32(34, 197, 94, 255);

    [SerializeField]
    private Color failureColor =
        new Color32(239, 68, 68, 255);

    [SerializeField]
    private Color warningColor =
        new Color32(245, 158, 11, 255);

    [SerializeField]
    private Color neutralColor =
        Color.white;

    [Header("Runtime State")]
    [SerializeField]
    private bool resultsVisible;

    private bool initialized;

    public bool ResultsVisible => resultsVisible;

    private void Awake()
    {
        // Verificar todas las referencias necesarias.
        if (!ValidateReferences())
        {
            Debug.LogError(
                "[ResultsUI] Missing or invalid references.",
                this
            );

            enabled = false;
            return;
        }

        initialized = true;

        // Ocultar los resultados al iniciar la partida.
        resultsCanvas.SetActive(false);
        resultsVisible = false;
    }

    public void ShowResults()
    {
        if (!initialized ||
            !isActiveAndEnabled ||
            resultsVisible)
        {
            return;
        }

        // Verificar que existan resultados definitivos.
        if (!resultsManager.HasResult ||
            resultsManager.FinalResult == null)
        {
            Debug.LogWarning(
                "[ResultsUI] No final results available.",
                this
            );

            return;
        }

        SimulationResult result =
            resultsManager.FinalResult;

        // Actualizar la interfaz antes de mostrarla.
        UpdateHeader(result);
        UpdatePlayerResults(result);
        UpdateNPCResults(result);
        UpdateFireEquipmentResults(result);

        // Cambiar de la interfaz de juego a resultados.
        hudCanvas.SetActive(false);
        resultsCanvas.SetActive(true);

        resultsVisible = true;

        Debug.Log(
            $"[ResultsUI] Results displayed. " +
            $"State: {result.FinalState}.",
            this
        );
    }

    private void UpdateHeader(SimulationResult result)
    {
        // Diferenciar una evacuacion exitosa de una fallida.
        if (result.IsSuccessful)
        {
            resultTitle.text = "EVACUATION COMPLETED";
            resultTitle.color = successColor;

            resultDescription.text =
                "You have successfully reached a safe zone.";
        }
        else
        {
            resultTitle.text = "EVACUATION FAILED";
            resultTitle.color = failureColor;

            resultDescription.text =
                "You did not reach a safe zone.";
        }
    }

    private void UpdatePlayerResults(
        SimulationResult result)
    {
        // Mostrar el tiempo definitivo.
        timeValue.text = result.FormattedTime;

        // Mostrar la salud y el dano recibido.
        healthValue.text =
            $"{result.RemainingHealth:0.#} / " +
            $"{result.MaxHealth:0.#}";

        damageValue.text =
            $"{result.DamageReceived:0.#} HP";

        // Cambiar el color segun la salud restante.
        if (result.HealthPercentage <= 25f)
        {
            healthValue.color = failureColor;
        }
        else if (result.HealthPercentage <= 50f)
        {
            healthValue.color = warningColor;
        }
        else
        {
            healthValue.color = successColor;
        }

        // Mostrar la zona segura alcanzada.
        safeZoneValue.text =
            result.PlayerEvacuated &&
            !string.IsNullOrWhiteSpace(
                result.ReachedSafeZone
            )
                ? result.ReachedSafeZone
                : "Not reached";
    }

    private void UpdateNPCResults(
        SimulationResult result)
    {
        // Mostrar las estadisticas congeladas de los NPC.
        evacuatedValue.text =
            $"{result.EvacuatedNPCs} / {result.TotalNPCs}";

        percentageValue.text =
            $"{result.EvacuationPercentage:F1}%";

        evacuatedLabel.text =
            $"Evacuated: {result.EvacuatedNPCs}";

        remainingLabel.text =
            $"Remaining: {result.NonEvacuatedNPCs}";

        // Convertir el porcentaje a un rango de 0 a 1.
        float progress = Mathf.Clamp01(
            result.EvacuationPercentage / 100f
        );

        // Ajustar el ancho mediante los anclajes.
        progressFill.anchorMin = Vector2.zero;

        progressFill.anchorMax =
            new Vector2(progress, 1f);

        progressFill.offsetMin = Vector2.zero;
        progressFill.offsetMax = Vector2.zero;
    }

    private void UpdateFireEquipmentResults(
        SimulationResult result)
    {
        // Mostrar los resultados de incendios.
        extinguishedFiresValue.text =
            result.ExtinguishedFires.ToString();

        extinguishedFiresValue.color =
            result.ExtinguishedFires > 0
                ? successColor
                : neutralColor;

        activeFiresValue.text =
            result.ActiveFires.ToString();

        activeFiresValue.color =
            result.ActiveFires > 0
                ? warningColor
                : neutralColor;

        // Mostrar las estadisticas de los extintores.
        usedExtinguishersValue.text =
            $"{result.UsedExtinguishers} / " +
            $"{result.TotalExtinguishers}";

        emptyExtinguishersValue.text =
            result.EmptyExtinguishers.ToString();
    }

    private bool ValidateReferences()
    {
        // El controlador debe permanecer fuera de los Canvas.
        return resultsManager != null &&
               hudCanvas != null &&
               resultsCanvas != null &&
               hudCanvas != resultsCanvas &&
               !transform.IsChildOf(hudCanvas.transform) &&
               !transform.IsChildOf(resultsCanvas.transform) &&
               resultTitle != null &&
               resultDescription != null &&
               timeValue != null &&
               healthValue != null &&
               damageValue != null &&
               safeZoneValue != null &&
               evacuatedValue != null &&
               percentageValue != null &&
               evacuatedLabel != null &&
               remainingLabel != null &&
               progressFill != null &&
               extinguishedFiresValue != null &&
               activeFiresValue != null &&
               usedExtinguishersValue != null &&
               emptyExtinguishersValue != null;
    }
}

