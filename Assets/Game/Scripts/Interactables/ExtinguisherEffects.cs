
using UnityEngine;

public class ExtinguisherEffects : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform sprayOrigin;
    [SerializeField] private ParticleSystem sprayParticles;
    [SerializeField] private AudioSource sprayAudio;

    [Header("Runtime State")]
    [SerializeField] private bool isSpraying;

    private Quaternion originalSprayRotation;
    private bool initialized;

    public bool IsSpraying => isSpraying;

    private void Awake()
    {
        // Verificar las referencias necesarias.
        if (sprayOrigin == null ||
            sprayParticles == null ||
            sprayAudio == null)
        {
            Debug.LogError(
                $"[ExtinguisherEffects] Missing references: {name}.",
                this
            );

            enabled = false;
            return;
        }

        originalSprayRotation =
            sprayOrigin.localRotation;

        initialized = true;

        ClearEffects();
    }

    public bool StartSpray()
    {
        if (!initialized || !isActiveAndEnabled)
            return false;

        if (isSpraying)
            return true;

        isSpraying = true;

        sprayParticles.Play();

        if (sprayAudio.clip != null)
        {
            sprayAudio.Play();
        }

        return true;
    }

    public void UpdateSprayDirection(
        Vector3 targetPosition)
    {
        if (!initialized || !isActiveAndEnabled)
            return;

        // Orientar la descarga hacia el objetivo.
        Vector3 direction =
            targetPosition - sprayOrigin.position;

        if (direction.sqrMagnitude < 0.0001f)
            return;

        sprayOrigin.rotation =
            Quaternion.LookRotation(
                direction.normalized,
                Vector3.up
            );
    }

    public void StopSpray()
    {
        if (!initialized || !isSpraying)
            return;

        isSpraying = false;

        // Detener la emision conservando las
        // particulas que ya fueron emitidas.
        sprayParticles.Stop(
            true,
            ParticleSystemStopBehavior.StopEmitting
        );

        sprayAudio.Stop();
    }

    public void ClearEffects()
    {
        if (!initialized)
            return;

        isSpraying = false;

        sprayParticles.Stop(
            true,
            ParticleSystemStopBehavior.StopEmittingAndClear
        );

        sprayAudio.Stop();

        sprayOrigin.localRotation =
            originalSprayRotation;
    }

    private void OnDisable()
    {
        if (initialized)
        {
            ClearEffects();
        }
    }
}

