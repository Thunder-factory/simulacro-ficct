
using UnityEngine;

[RequireComponent(typeof(PlayerHealth))]
public class PlayerSmokeDamage : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform exposurePoint;
    [SerializeField] private Transform smokeZonesContainer;

    [Header("Damage Settings")]
    [SerializeField, Min(0f)]
    private float maxDamagePerSecond = 5f;

    [Header("Runtime State")]
    [SerializeField] private bool isExposedToSmoke;

    [SerializeField, Range(0f, 1f)]
    private float currentSmokeDensity;

    [SerializeField]
    private float currentDamagePerSecond;

    private PlayerHealth playerHealth;
    private SmokeController[] smokeZones;

    private bool initialized;

    public bool IsExposedToSmoke => isExposedToSmoke;

    public float CurrentSmokeDensity =>
        currentSmokeDensity;

    public float CurrentDamagePerSecond =>
        currentDamagePerSecond;

    private void Awake()
    {
        playerHealth = GetComponent<PlayerHealth>();

        // Validar las referencias de la escena.
        if (exposurePoint == null ||
            smokeZonesContainer == null)
        {
            Debug.LogError(
                "[PlayerSmokeDamage] Missing references.",
                this
            );

            enabled = false;
            return;
        }

        // Registrar las zonas de humo existentes.
        smokeZones = smokeZonesContainer
            .GetComponentsInChildren<SmokeController>();

        initialized = true;

        ClearExposure();
    }

    private void LateUpdate()
    {
        if (!initialized)
            return;

        // Detener la exposicion fuera de una emergencia.
        if (!playerHealth.CanTakeDamage)
        {
            ClearExposure();
            return;
        }

        UpdateSmokeExposure();
        ApplySmokeDamage();

        if (!playerHealth.CanTakeDamage)
        {
            ClearExposure();
        }
    }

    private void UpdateSmokeExposure()
    {
        float highestDensity = 0f;

        foreach (SmokeController zone in smokeZones)
        {
            if (zone == null || !zone.IsHazardous)
                continue;

            // Comprobar si el jugador respira dentro de la zona.
            if (!zone.ContainsPosition(exposurePoint.position))
                continue;

            // Evitar acumular dano entre zonas superpuestas.
            highestDensity = Mathf.Max(
                highestDensity,
                zone.SmokeDensity
            );
        }

        currentSmokeDensity = highestDensity;

        bool wasExposed = isExposedToSmoke;

        isExposedToSmoke = currentSmokeDensity > 0f;

        currentDamagePerSecond =
            maxDamagePerSecond * currentSmokeDensity;

        // Notificar solamente los cambios de exposicion.
        if (isExposedToSmoke && !wasExposed)
        {
            Debug.Log(
                "[PlayerSmokeDamage] Player exposed to smoke.",
                this
            );
        }
        else if (!isExposedToSmoke && wasExposed)
        {
            Debug.Log(
                "[PlayerSmokeDamage] Smoke exposure ended.",
                this
            );
        }
    }

    private void ApplySmokeDamage()
    {
        if (!isExposedToSmoke)
            return;

        // Aplicar dano proporcional a la densidad del humo.
        float damage =
            currentDamagePerSecond * Time.deltaTime;

        playerHealth.TakeDamage(damage);
    }

    private void ClearExposure()
    {
        isExposedToSmoke = false;
        currentSmokeDensity = 0f;
        currentDamagePerSecond = 0f;
    }

    private void OnDisable()
    {
        ClearExposure();
    }
}

