
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[DefaultExecutionOrder(100)]
public class InteractionUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private PlayerInteraction playerInteraction;

    [Header("Crosshair")]
    [SerializeField]
    private GameObject crosshair;

    [SerializeField]
    private Image horizontal;

    [SerializeField]
    private Image vertical;

    [Header("Interaction Prompt")]
    [SerializeField]
    private GameObject interactionPrompt;

    [SerializeField]
    private TMP_Text promptLabel;

    [Header("Color Settings")]
    [SerializeField]
    private Color normalColor = Color.white;

    [SerializeField]
    private Color interactableColor =
        new Color32(34, 197, 94, 255);

    private bool initialized;

    private void Awake()
    {
        // Verificar las referencias del HUD.
        if (playerInteraction == null ||
            crosshair == null ||
            horizontal == null ||
            vertical == null ||
            interactionPrompt == null ||
            promptLabel == null)
        {
            Debug.LogError(
                "[InteractionUI] Missing references.",
                this
            );

            enabled = false;
            return;
        }

        initialized = true;

        HideUI();
    }

    private void LateUpdate()
    {
        if (!initialized)
            return;

        UpdateUI();
    }

    private void UpdateUI()
    {
        // Ocultar la interfaz si el jugador
        // no puede realizar interacciones.
        if (playerInteraction == null ||
            !playerInteraction.CanShowInteractionUI)
        {
            HideUI();
            return;
        }

        SetVisibility(crosshair, true);

        bool hasTarget =
            playerInteraction.HasInteractable;

        // Actualizar el color de la mira.
        SetCrosshairColor(
            hasTarget
                ? interactableColor
                : normalColor
        );

        // Mostrar el mensaje solo si existe
        // un objeto interactivo disponible.
        SetVisibility(
            interactionPrompt,
            hasTarget
        );

        if (hasTarget)
        {
            string prompt =
                playerInteraction.CurrentPrompt;

            if (promptLabel.text != prompt)
            {
                promptLabel.text = prompt;
            }
        }
        else if (promptLabel.text != string.Empty)
        {
            promptLabel.text = string.Empty;
        }
    }

    private void SetCrosshairColor(Color color)
    {
        if (horizontal.color != color)
        {
            horizontal.color = color;
        }

        if (vertical.color != color)
        {
            vertical.color = color;
        }
    }

    private void SetVisibility(
        GameObject target,
        bool visible)
    {
        // Evitar cambiar el estado del objeto
        // innecesariamente en cada frame.
        if (target.activeSelf != visible)
        {
            target.SetActive(visible);
        }
    }

    private void HideUI()
    {
        SetVisibility(crosshair, false);
        SetVisibility(interactionPrompt, false);

        SetCrosshairColor(normalColor);

        promptLabel.text = string.Empty;
    }

    private void OnDisable()
    {
        if (initialized)
        {
            HideUI();
        }
    }
}

