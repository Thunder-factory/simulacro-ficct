
using UnityEngine;

public class AlarmController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Light alarmLight;
    [SerializeField] private AudioSource alarmAudio;
    [SerializeField] private Renderer lensRenderer;

    [Header("Light Settings")]
    [SerializeField, Min(0f)]
    private float maxLightIntensity = 2.5f;

    [SerializeField, Range(0.1f, 2f)]
    private float pulseFrequency = 1f;

    [Header("Emission Settings")]
    [SerializeField] private Color emissionColor =
        new Color32(255, 32, 32, 255);

    [SerializeField, Min(0f)]
    private float emissionIntensity = 3f;

    [Header("Runtime State")]
    [SerializeField] private bool isAlarmActive;

    [SerializeField, Range(0f, 1f)]
    private float currentPulse;

    private MaterialPropertyBlock propertyBlock;

    private static readonly int EmissionColorId =
        Shader.PropertyToID("_EmissionColor");

    private float elapsedTime;
    private bool initialized;

    public bool IsAlarmActive => isAlarmActive;

    private void Awake()
    {
        // Validar las referencias de la alarma.
        if (alarmLight == null ||
            alarmAudio == null ||
            lensRenderer == null)
        {
            Debug.LogError(
                $"[Alarm] Missing references: {gameObject.name}",
                this
            );

            enabled = false;
            return;
        }

        Material lensMaterial = lensRenderer.sharedMaterial;

        // Verificar que el material admita emision.
        if (lensMaterial == null ||
            !lensMaterial.HasProperty(EmissionColorId))
        {
            Debug.LogError(
                $"[Alarm] Invalid lens material: {gameObject.name}",
                this
            );

            enabled = false;
            return;
        }

        // Habilitar explicitamente la emision del shader.
        lensMaterial.EnableKeyword("_EMISSION");

        propertyBlock = new MaterialPropertyBlock();

        initialized = true;

        // Garantizar que la alarma comience apagada.
        DisableEffects();
    }

    private void Update()
    {
        if (!initialized || !isAlarmActive)
            return;

        elapsedTime += Time.deltaTime;

        UpdateAlarmPulse();
    }

    public void ActivateAlarm()
    {
        if (!initialized ||
            !isActiveAndEnabled ||
            isAlarmActive)
            return;

        isAlarmActive = true;
        elapsedTime = 0f;

        alarmLight.enabled = true;

        if (alarmAudio.clip != null)
        {
            alarmAudio.Play();
        }

        UpdateAlarmPulse();

        Debug.Log(
            $"[Alarm] {gameObject.name} activated.",
            this
        );
    }

    public void DeactivateAlarm()
    {
        if (!initialized || !isAlarmActive)
            return;

        DisableEffects();

        Debug.Log(
            $"[Alarm] {gameObject.name} deactivated.",
            this
        );
    }

    private void UpdateAlarmPulse()
    {
        // Generar un pulso suave entre 0 y 1.
        float angle =
            elapsedTime * pulseFrequency * Mathf.PI * 2f;

        currentPulse =
            (1f - Mathf.Cos(angle)) * 0.5f;

        // Actualizar la intensidad de la luz.
        alarmLight.intensity =
            maxLightIntensity * currentPulse;

        // Sincronizar la emision con la luz.
        Color currentEmission =
            emissionColor * emissionIntensity * currentPulse;

        SetLensEmission(currentEmission);
    }

    private void SetLensEmission(Color color)
    {
        // Modificar la emision de esta instancia
        // sin cambiar el color del material compartido.
        lensRenderer.GetPropertyBlock(propertyBlock);

        propertyBlock.SetColor(EmissionColorId, color);

        lensRenderer.SetPropertyBlock(propertyBlock);
    }

    private void DisableEffects()
    {
        isAlarmActive = false;
        elapsedTime = 0f;
        currentPulse = 0f;

        alarmLight.intensity = 0f;
        alarmLight.enabled = false;

        alarmAudio.Stop();

        SetLensEmission(Color.black);
    }

    private void OnDisable()
    {
        if (initialized)
        {
            DisableEffects();
        }
    }

    [ContextMenu("Test Activate Alarm")]
    private void TestActivateAlarm()
    {
        if (Application.isPlaying)
        {
            ActivateAlarm();
        }
    }

    [ContextMenu("Test Deactivate Alarm")]
    private void TestDeactivateAlarm()
    {
        if (Application.isPlaying)
        {
            DeactivateAlarm();
        }
    }
}
