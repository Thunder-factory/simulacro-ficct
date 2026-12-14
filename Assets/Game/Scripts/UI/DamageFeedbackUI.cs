
using UnityEngine;
using UnityEngine.UI;

public class DamageFeedbackUI : MonoBehaviour
{
    [Header("Player References")]
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private PlayerBurning playerBurning;
    [SerializeField] private PlayerSmokeDamage playerSmokeDamage;

    [Header("UI References")]
    [SerializeField] private RawImage damageOverlay;
    [SerializeField] private GameObject burningWarning;
    [SerializeField] private GameObject smokeWarning;
    [SerializeField] private GameObject lowHealthWarning;

    [Header("Damage Feedback Settings")]
    [SerializeField] private Color damageColor =
        new Color32(220, 38, 38, 255);

    [SerializeField, Range(0f, 1f)]
    private float damageFlashOpacity = 0.35f;

    [SerializeField, Range(0f, 1f)]
    private float lowHealthOpacity = 0.18f;

    [SerializeField, Range(0f, 1f)]
    private float lowHealthThreshold = 0.3f;

    [SerializeField, Min(0.01f)]
    private float fadeInSpeed = 3f;

    [SerializeField, Min(0.01f)]
    private float fadeOutSpeed = 0.8f;

    [SerializeField, Min(0f)]
    private float damageHoldDuration = 0.15f;

    [Header("Runtime State")]
    [SerializeField] private float currentOverlayOpacity;
    [SerializeField] private float damageHoldTimer;
    [SerializeField] private bool isLowHealth;

    private Texture2D vignetteTexture;
    private float previousHealth;
    private bool initialized;
    private bool healthInitialized;

    private void Awake()
    {
        // Validar las referencias del jugador y la interfaz.
        if (playerHealth == null ||
            playerBurning == null ||
            playerSmokeDamage == null ||
            damageOverlay == null ||
            burningWarning == null ||
            smokeWarning == null ||
            lowHealthWarning == null)
        {
            Debug.LogError(
                "[DamageFeedbackUI] Missing references.",
                this
            );

            enabled = false;
            return;
        }

        // Generar una sola vez la textura de la vineta.
        vignetteTexture = GenerateVignetteTexture(256);

        damageOverlay.texture = vignetteTexture;
        damageOverlay.raycastTarget = false;

        initialized = true;

        ClearFeedback();
    }

    private void Start()
    {
        if (!initialized)
            return;

        // Registrar la salud inicial sin producir un destello.
        previousHealth = playerHealth.CurrentHealth;
        healthInitialized = true;
    }

    private void LateUpdate()
    {
        if (!initialized || !healthInitialized)
            return;

        // Limpiar las advertencias al terminar la emergencia.
        if (!playerHealth.CanTakeDamage)
        {
            ClearFeedback();
            return;
        }

        UpdateWarnings();
        UpdateDamageOverlay();
    }

    public void OnHealthChanged(float currentHealth)
    {
        if (!initialized || !isActiveAndEnabled)
            return;

        // La primera notificacion establece la salud inicial.
        if (!healthInitialized)
        {
            previousHealth = currentHealth;
            healthInitialized = true;
            return;
        }

        // Detectar si el jugador ha perdido salud.
        if (currentHealth < previousHealth)
        {
            damageHoldTimer = damageHoldDuration;
        }

        previousHealth = currentHealth;

        if (playerHealth.IsDead)
        {
            ClearFeedback();
        }
    }

    private void UpdateWarnings()
    {
        // Mostrar la advertencia durante toda la quemadura.
        SetWarning(
            burningWarning,
            playerBurning.IsBurning
        );

        // Mostrar la advertencia durante la exposicion peligrosa.
        SetWarning(
            smokeWarning,
            playerSmokeDamage.IsExposedToSmoke
        );

        // Detectar el estado de salud critica.
        isLowHealth =
            playerHealth.NormalizedHealth <= lowHealthThreshold;

        SetWarning(lowHealthWarning, isLowHealth);
    }

    private void UpdateDamageOverlay()
    {
        // Mantener un efecto leve mientras la salud sea critica.
        float targetOpacity = isLowHealth
            ? lowHealthOpacity
            : 0f;

        // Aumentar la opacidad al recibir dano.
        if (damageHoldTimer > 0f)
        {
            targetOpacity = Mathf.Max(
                targetOpacity,
                damageFlashOpacity
            );

            damageHoldTimer = Mathf.Max(
                0f,
                damageHoldTimer - Time.deltaTime
            );
        }

        // Utilizar velocidades distintas de entrada y salida.
        float fadeSpeed =
            targetOpacity > currentOverlayOpacity
            ? fadeInSpeed
            : fadeOutSpeed;

        currentOverlayOpacity = Mathf.MoveTowards(
            currentOverlayOpacity,
            targetOpacity,
            fadeSpeed * Time.deltaTime
        );

        ApplyOverlayOpacity();
    }

    private void ApplyOverlayOpacity()
    {
        Color color = damageColor;
        color.a = currentOverlayOpacity;

        damageOverlay.color = color;
    }

    private void SetWarning(
        GameObject warning,
        bool visible)
    {
        // Evitar activar o desactivar objetos innecesariamente.
        if (warning.activeSelf != visible)
        {
            warning.SetActive(visible);
        }
    }

    private Texture2D GenerateVignetteTexture(int size)
    {
        Texture2D texture = new Texture2D(
            size,
            size,
            TextureFormat.RGBA32,
            false
        );

        texture.name = "RuntimeDamageVignette";
        texture.wrapMode = TextureWrapMode.Clamp;
        texture.filterMode = FilterMode.Bilinear;

        Color32[] pixels = new Color32[size * size];

        const float innerRadius = 0.55f;
        const float outerRadius = 1f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                // Convertir las coordenadas al rango [-1, 1].
                float nx =
                    x / (float)(size - 1) * 2f - 1f;

                float ny =
                    y / (float)(size - 1) * 2f - 1f;

                // Calcular la distancia desde el centro.
                float distance = Mathf.Sqrt(
                    nx * nx + ny * ny
                );

                // Calcular una transicion suave del canal alpha.
                float t = Mathf.InverseLerp(
                    innerRadius,
                    outerRadius,
                    distance
                );

                float alpha = Mathf.SmoothStep(
                    0f,
                    1f,
                    t
                );

                byte alphaByte = (byte)Mathf.RoundToInt(
                    alpha * 255f
                );

                pixels[y * size + x] = new Color32(
                    255,
                    255,
                    255,
                    alphaByte
                );
            }
        }

        texture.SetPixels32(pixels);

        // Subir la textura a la GPU y liberar su copia de CPU.
        texture.Apply(false, true);

        return texture;
    }

    private void ClearFeedback()
    {
        if (!initialized)
            return;

        currentOverlayOpacity = 0f;
        damageHoldTimer = 0f;
        isLowHealth = false;

        SetWarning(burningWarning, false);
        SetWarning(smokeWarning, false);
        SetWarning(lowHealthWarning, false);

        ApplyOverlayOpacity();
    }

    private void OnEnable()
    {
        if (!initialized)
            return;

        previousHealth = playerHealth.CurrentHealth;
        healthInitialized = true;
    }

    private void OnDisable()
    {
        ClearFeedback();
    }

    private void OnDestroy()
    {
        // Liberar la textura generada durante la ejecucion.
        if (vignetteTexture != null)
        {
            Destroy(vignetteTexture);
        }
    }
}

