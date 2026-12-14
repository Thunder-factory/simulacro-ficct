
using UnityEngine;

public class SmokeController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ParticleSystem smokeParticles;
    [SerializeField] private BoxCollider exposureZone;

    [Header("Smoke Settings")]
    [SerializeField, Min(0f)]
    private float maxEmissionRate = 25f;

    [SerializeField, Min(0.1f)]
    private float buildupTime = 30f;

    [SerializeField, Min(0.1f)]
    private float dissipationTime = 20f;

    [SerializeField, Range(0f, 1f)]
    private float exposureThreshold = 0.2f;

    [Header("Runtime State")]
    [SerializeField] private bool isGeneratingSmoke;

    [SerializeField, Range(0f, 1f)]
    private float smokeDensity;

    private bool initialized;

    public bool IsGeneratingSmoke => isGeneratingSmoke;
    public float SmokeDensity => smokeDensity;

    public bool IsHazardous =>
        initialized &&
        isActiveAndEnabled &&
        exposureZone != null &&
        exposureZone.enabled &&
        smokeDensity > 0f &&
        smokeDensity >= exposureThreshold;

    public bool ContainsPosition(Vector3 worldPosition)
    {
        if (!initialized || !isActiveAndEnabled)
            return false;

        // Convertir la posicion al espacio local del collider.
        Vector3 localPosition = exposureZone.transform
            .InverseTransformPoint(worldPosition);

        Bounds localBounds = new Bounds(
            exposureZone.center,
            exposureZone.size
        );

        // Comprobar si la posicion esta dentro de la zona.
        return localBounds.Contains(localPosition);
    }

    private void Awake()
    {
        // Validar las referencias de la zona.
        if (smokeParticles == null ||
            exposureZone == null)
        {
            Debug.LogError(
                $"[Smoke] Missing references: {gameObject.name}",
                this
            );

            enabled = false;
            return;
        }

        initialized = true;

        // Garantizar que la zona comience sin humo.
        ClearSmoke();
    }

    private void Update()
    {
        if (!initialized)
            return;

        if (!isGeneratingSmoke && smokeDensity <= 0f)
            return;

        UpdateSmokeDensity();
        UpdateSmokeEffects();
    }

    public void StartSmoke()
    {
        if (!initialized ||
            !isActiveAndEnabled ||
            isGeneratingSmoke)
            return;

        isGeneratingSmoke = true;

        if (!smokeParticles.isPlaying)
        {
            smokeParticles.Play();
        }

        Debug.Log(
            $"[Smoke] {gameObject.name} started generating smoke.",
            this
        );
    }

    public void StopSmoke()
    {
        if (!initialized || !isGeneratingSmoke)
            return;

        // Iniciar la disipacion progresiva.
        isGeneratingSmoke = false;

        Debug.Log(
            $"[Smoke] {gameObject.name} started dissipating.",
            this
        );
    }

    private void UpdateSmokeDensity()
    {
        float targetDensity =
            isGeneratingSmoke ? 1f : 0f;

        float transitionTime =
            isGeneratingSmoke
                ? buildupTime
                : dissipationTime;

        smokeDensity = Mathf.MoveTowards(
            smokeDensity,
            targetDensity,
            Time.deltaTime / Mathf.Max(0.1f, transitionTime)
        );
    }

    private void UpdateSmokeEffects()
    {
        // Ajustar la emision segun la densidad actual.
        var emission = smokeParticles.emission;

        emission.rateOverTime =
            maxEmissionRate * smokeDensity;

        // Activar la zona de exposicion cuando exista
        // suficiente densidad de humo.
        exposureZone.enabled =
            smokeDensity > 0f &&
            smokeDensity >= exposureThreshold;

        if (!isGeneratingSmoke && smokeDensity <= 0f)
        {
            // Permitir que las particulas restantes
            // desaparezcan naturalmente.
            smokeParticles.Stop(
                true,
                ParticleSystemStopBehavior.StopEmitting
            );

            Debug.Log(
                $"[Smoke] {gameObject.name} smoke dissipated.",
                this
            );
        }
    }

    public void ClearSmoke()
    {
        if (!initialized)
            return;

        isGeneratingSmoke = false;
        smokeDensity = 0f;

        var emission = smokeParticles.emission;
        emission.rateOverTime = 0f;

        smokeParticles.Stop(
            true,
            ParticleSystemStopBehavior.StopEmittingAndClear
        );

        exposureZone.enabled = false;
    }

    private void OnDisable()
    {
        if (initialized)
        {
            ClearSmoke();
        }
    }

    [ContextMenu("Test Start Smoke")]
    private void TestStartSmoke()
    {
        if (Application.isPlaying)
        {
            StartSmoke();
        }
    }

    [ContextMenu("Test Stop Smoke")]
    private void TestStopSmoke()
    {
        if (Application.isPlaying)
        {
            StopSmoke();
        }
    }

    [ContextMenu("Test Clear Smoke")]
    private void TestClearSmoke()
    {
        if (Application.isPlaying)
        {
            ClearSmoke();
        }
    }
}

