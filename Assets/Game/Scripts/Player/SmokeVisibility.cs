
using UnityEngine;

public class SmokeVisibility : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform playerCamera;
    [SerializeField] private Transform smokeZonesContainer;

    [Header("Visibility Settings")]
    [SerializeField] private Color smokeFogColor =
        new Color32(85, 85, 85, 255);

    [SerializeField, Min(0f)]
    private float maxFogDensity = 0.18f;

    [SerializeField, Min(0.1f)]
    private float transitionSpeed = 1.5f;

    [Header("Runtime State")]
    [SerializeField, Range(0f, 1f)]
    private float targetSmokeDensity;

    [SerializeField, Range(0f, 1f)]
    private float currentSmokeDensity;

    [SerializeField]
    private float currentFogDensity;

    private SmokeController[] smokeZones;

    private bool originalFogEnabled;
    private FogMode originalFogMode;
    private Color originalFogColor;
    private float originalFogDensity;

    private bool initialized;

    private void Awake()
    {
        // Validar las referencias.
        if (playerCamera == null ||
            smokeZonesContainer == null)
        {
            Debug.LogError(
                "[SmokeVisibility] Missing references.",
                this
            );

            enabled = false;
            return;
        }

        smokeZones = smokeZonesContainer
            .GetComponentsInChildren<SmokeController>();

        initialized = true;
    }

    private void OnEnable()
    {
        if (!initialized)
            return;

        // Guardar la configuracion original de la niebla.
        originalFogEnabled = RenderSettings.fog;
        originalFogMode = RenderSettings.fogMode;
        originalFogColor = RenderSettings.fogColor;
        originalFogDensity = RenderSettings.fogDensity;

        targetSmokeDensity = 0f;
        currentSmokeDensity = 0f;
        currentFogDensity = 0f;
    }

    private void LateUpdate()
    {
        if (!initialized)
            return;

        UpdateTargetDensity();

        // Suavizar las transiciones entre zonas.
        currentSmokeDensity = Mathf.MoveTowards(
            currentSmokeDensity,
            targetSmokeDensity,
            transitionSpeed * Time.deltaTime
        );

        ApplyVisibility();
    }

    private void UpdateTargetDensity()
    {
        targetSmokeDensity = 0f;

        foreach (SmokeController zone in smokeZones)
        {
            if (zone == null ||
                !zone.isActiveAndEnabled ||
                zone.SmokeDensity <= 0f)
                continue;

            if (!zone.ContainsPosition(
                playerCamera.position))
                continue;

            // Utilizar la zona con mayor densidad.
            targetSmokeDensity = Mathf.Max(
                targetSmokeDensity,
                zone.SmokeDensity
            );
        }
    }

    private void ApplyVisibility()
    {
        currentFogDensity =
            maxFogDensity * currentSmokeDensity;

        if (currentSmokeDensity <= 0f)
        {
            RestoreOriginalFog();
            return;
        }

        RenderSettings.fog = true;
        RenderSettings.fogMode =
            FogMode.ExponentialSquared;

        RenderSettings.fogColor = smokeFogColor;
        RenderSettings.fogDensity = currentFogDensity;
    }

    private void RestoreOriginalFog()
    {
        RenderSettings.fog = originalFogEnabled;
        RenderSettings.fogMode = originalFogMode;
        RenderSettings.fogColor = originalFogColor;
        RenderSettings.fogDensity = originalFogDensity;
    }

    private void OnDisable()
    {
        if (initialized)
        {
            RestoreOriginalFog();
        }
    }
}

