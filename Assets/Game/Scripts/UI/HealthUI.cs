
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HealthUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private Image healthFill;
    [SerializeField] private TMP_Text healthValue;

    [Header("Health Colors")]
    [SerializeField] private Color healthyColor =
        new Color32(34, 197, 94, 255);

    [SerializeField] private Color warningColor =
        new Color32(245, 158, 11, 255);

    [SerializeField] private Color criticalColor =
        new Color32(239, 68, 68, 255);

    [Header("Health Thresholds")]
    [SerializeField, Range(0f, 1f)]
    private float healthyThreshold = 0.6f;

    [SerializeField, Range(0f, 1f)]
    private float criticalThreshold = 0.3f;

    private RectTransform fillRect;
    private bool initialized;

    private void Awake()
    {
        // Validar las referencias de la interfaz.
        if (playerHealth == null ||
            healthFill == null ||
            healthValue == null)
        {
            Debug.LogError(
                "[HealthUI] Missing references.",
                this
            );

            enabled = false;
            return;
        }

        fillRect = healthFill.rectTransform;
        initialized = true;
    }

    private void Start()
    {
        // Mostrar la salud inicial del jugador.
        UpdateHealth(playerHealth.CurrentHealth);
    }

    public void UpdateHealth(float currentHealth)
    {
        if (!initialized)
            return;

        float maxHealth = playerHealth.MaxHealth;

        // Convertir la salud actual a un valor entre 0 y 1.
        float normalizedHealth = Mathf.Clamp01(
            currentHealth / maxHealth
        );

        UpdateHealthBar(normalizedHealth);
        UpdateHealthColor(normalizedHealth);
        UpdateHealthText(currentHealth, maxHealth);
    }

    private void UpdateHealthBar(float normalizedHealth)
    {
        // Ajustar el ancho de la barra desde la izquierda.
        fillRect.anchorMin = Vector2.zero;

        fillRect.anchorMax = new Vector2(
            normalizedHealth,
            1f
        );

        fillRect.offsetMin = Vector2.zero;
        fillRect.offsetMax = Vector2.zero;
    }

    private void UpdateHealthColor(float normalizedHealth)
    {
        // Cambiar el color segun la salud restante.
        if (normalizedHealth > healthyThreshold)
        {
            healthFill.color = healthyColor;
        }
        else if (normalizedHealth > criticalThreshold)
        {
            healthFill.color = warningColor;
        }
        else
        {
            healthFill.color = criticalColor;
        }
    }

    private void UpdateHealthText(
        float currentHealth,
        float maxHealth)
    {
        // Mostrar valores enteros sin decimales.
        int current = Mathf.CeilToInt(currentHealth);
        int maximum = Mathf.CeilToInt(maxHealth);

        healthValue.text = $"{current} / {maximum}";
    }
}
