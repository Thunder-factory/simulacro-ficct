
using UnityEngine;
using UnityEngine.AI;

public class FireSource : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ParticleSystem flames;
    [SerializeField] private ParticleSystem smoke;
    [SerializeField] private Light fireLight;
    [SerializeField] private AudioSource fireAudio;
    [SerializeField] private BoxCollider damageZone;

    [Header("Navigation")]
    [SerializeField]
    private NavMeshObstacle navigationObstacle;

    [Header("Light Settings")]
    [SerializeField, Min(0f)] private float baseIntensity = 3f;
    [SerializeField, Min(0f)] private float flickerAmount = 1f;
    [SerializeField, Min(0f)] private float flickerSpeed = 8f;

    [Header("Runtime State")]
    [SerializeField] private bool isBurning;

    public bool IsBurning => isBurning;

    private float flickerOffset;
    private bool initialized;

    private void Awake()
    {
        // Verificar las referencias del incendio.
        if (flames == null ||
            smoke == null ||
            fireLight == null ||
            fireAudio == null ||
            navigationObstacle == null ||
            damageZone == null)
        {
            Debug.LogError(
                $"[Fire] Missing references: {gameObject.name}",
                this
            );

            enabled = false;
            return;
        }

        flickerOffset = Random.Range(0f, 100f);
        initialized = true;

        // Garantizar que el incendio comience apagado.
        DisableEffects();
    }

    private void Update()
    {
        if (!isBurning)
            return;

        UpdateFireLight();
    }

    public void Ignite()
    {
        if (!initialized || !isActiveAndEnabled || isBurning)
            return;

        isBurning = true;

        flames.Play();
        smoke.Play();

        fireLight.intensity = baseIntensity;
        fireLight.enabled = true;

        if (fireAudio.clip != null)
        {
            fireAudio.Play();
        }

        damageZone.enabled = true;

        Debug.Log(
            $"[Fire] {gameObject.name} ignited.",
            this
        );

        // Bloquear la navegacion dentro del incendio activo.
        if (navigationObstacle != null)
        {
            navigationObstacle.enabled = true;
        }
    }

    public void Extinguish()
    {
        if (!initialized || !isBurning)
            return;

        DisableEffects();

        Debug.Log(
            $"[Fire] {gameObject.name} extinguished.",
            this
        );
    }

    private void DisableEffects()
    {
        isBurning = false;

        flames.Stop(
            true,
            ParticleSystemStopBehavior.StopEmittingAndClear
        );

        smoke.Stop(
            true,
            ParticleSystemStopBehavior.StopEmittingAndClear
        );

        fireLight.enabled = false;
        fireAudio.Stop();
        damageZone.enabled = false;

        // Restaurar la superficie navegable.
        if (navigationObstacle != null)
        {
            navigationObstacle.enabled = false;
        }
    }

    private void UpdateFireLight()
    {
        float noise = Mathf.PerlinNoise(
            Time.time * flickerSpeed,
            flickerOffset
        );

        float variation =
            (noise * 2f - 1f) * flickerAmount;

        fireLight.intensity = Mathf.Max(
            0f,
            baseIntensity + variation
        );
    }

    private void OnDisable()
    {
        if (initialized)
        {
            DisableEffects();
        }
    }

    [ContextMenu("Test Ignite")]
    private void TestIgnite()
    {
        if (Application.isPlaying)
        {
            Ignite();
        }
    }

    [ContextMenu("Test Extinguish")]
    private void TestExtinguish()
    {
        if (Application.isPlaying)
        {
            Extinguish();
        }
    }
}
