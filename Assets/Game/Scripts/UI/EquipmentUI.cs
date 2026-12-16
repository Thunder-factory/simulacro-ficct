
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[DefaultExecutionOrder(100)]
public class EquipmentUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private PlayerEquipment playerEquipment;

    [SerializeField]
    private PlayerInteraction playerInteraction;

    [SerializeField]
    private GameObject equipmentPanel;

    [SerializeField]
    private Image capacityFill;

    [SerializeField]
    private TMP_Text capacityValue;

    [SerializeField]
    private TMP_Text controlsLabel;

    [Header("Color Settings")]
    [SerializeField]
    private Color normalColor =
        new Color32(34, 197, 94, 255);

    [SerializeField]
    private Color warningColor =
        new Color32(245, 158, 11, 255);

    [SerializeField]
    private Color criticalColor =
        new Color32(239, 68, 68, 255);

    [SerializeField]
    private Color controlsColor =
        new Color32(226, 232, 240, 255);

    [Header("Capacity Thresholds")]
    [SerializeField, Range(0f, 1f)]
    private float warningThreshold = 0.5f;

    [SerializeField, Range(0f, 1f)]
    private float criticalThreshold = 0.2f;

    private RectTransform fillRect;
    private bool initialized;

    private void Awake()
    {
        // Verificar referencias del HUD.
        if (playerEquipment == null ||
            playerInteraction == null ||
            equipmentPanel == null ||
            capacityFill == null ||
            capacityValue == null ||
            controlsLabel == null)
        {
            Debug.LogError(
                "[EquipmentUI] Missing references.",
                this
            );

            enabled = false;
            return;
        }

        fillRect = capacityFill.rectTransform;

        initialized = true;

        equipmentPanel.SetActive(false);
    }

    private void LateUpdate()
    {
        if (!initialized)
            return;

        UpdateEquipmentUI();
    }

    private void UpdateEquipmentUI()
    {
        // Ocultar el panel cuando no exista
        // un extintor equipado o se pierda el control.
        if (!playerInteraction.CanShowInteractionUI ||
            !playerEquipment.HasExtinguisher)
        {
            SetPanelVisibility(false);
            return;
        }

        FireExtinguisher extinguisher =
            playerEquipment.EquippedExtinguisher;

        if (extinguisher == null ||
            extinguisher.Capacity == null)
        {
            SetPanelVisibility(false);
            return;
        }

        ExtinguisherCapacity capacity =
            extinguisher.Capacity;

        SetPanelVisibility(true);

        UpdateCapacityBar(
            capacity.NormalizedCapacity
        );

        UpdateCapacityText(
            capacity.NormalizedCapacity
        );

        UpdateControlsLabel(capacity.IsEmpty);
    }

    private void UpdateCapacityBar(float normalized)
    {
        normalized = Mathf.Clamp01(normalized);

        // Modificar el ancho desde la izquierda.
        fillRect.anchorMin = Vector2.zero;

        fillRect.anchorMax =
            new Vector2(normalized, 1f);

        fillRect.offsetMin = Vector2.zero;
        fillRect.offsetMax = Vector2.zero;

        if (normalized > warningThreshold)
        {
            capacityFill.color = normalColor;
        }
        else if (normalized > criticalThreshold)
        {
            capacityFill.color = warningColor;
        }
        else
        {
            capacityFill.color = criticalColor;
        }
    }

    private void UpdateCapacityText(float normalized)
    {
        int percentage = Mathf.CeilToInt(
            normalized * 100f
        );

        string value = $"{percentage}%";

        if (capacityValue.text != value)
        {
            capacityValue.text = value;
        }
    }

    private void UpdateControlsLabel(bool isEmpty)
    {
        string message = isEmpty
            ? "EMPTY - G to drop"
            : "LMB - Use | G - Drop";

        if (controlsLabel.text != message)
        {
            controlsLabel.text = message;
        }

        controlsLabel.color = isEmpty
            ? criticalColor
            : controlsColor;
    }

    private void SetPanelVisibility(bool visible)
    {
        if (equipmentPanel.activeSelf != visible)
        {
            equipmentPanel.SetActive(visible);
        }
    }

    private void OnDisable()
    {
        if (initialized)
        {
            SetPanelVisibility(false);
        }
    }
}

