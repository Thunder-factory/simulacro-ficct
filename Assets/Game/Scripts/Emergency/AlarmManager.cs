
using UnityEngine;

public class AlarmManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform alarmsContainer;

    [Header("Runtime State")]
    [SerializeField] private bool systemActive;
    [SerializeField] private int totalAlarmCount;
    [SerializeField] private int activeAlarmCount;

    private AlarmController[] alarms;
    private bool initialized;

    public bool SystemActive => systemActive;
    public int TotalAlarmCount => totalAlarmCount;
    public int ActiveAlarmCount => activeAlarmCount;

    private void Awake()
    {
        systemActive = false;

        // Validar el contenedor de alarmas.
        if (alarmsContainer == null)
        {
            Debug.LogError(
                "[AlarmManager] Alarms container not assigned.",
                this
            );

            enabled = false;
            return;
        }

        // Registrar todas las alarmas del edificio.
        alarms = alarmsContainer
            .GetComponentsInChildren<AlarmController>();

        totalAlarmCount = alarms.Length;
        activeAlarmCount = 0;

        initialized = true;

        Debug.Log(
            $"[AlarmManager] Registered {totalAlarmCount} alarms.",
            this
        );
    }

    private void Update()
    {
        if (initialized)
        {
            UpdateAlarmCount();
        }
    }

    public void StartAlarmSystem()
    {
        if (!initialized ||
            !isActiveAndEnabled ||
            systemActive)
            return;

        systemActive = true;

        // Activar todas las alarmas registradas.
        foreach (AlarmController alarm in alarms)
        {
            if (alarm != null)
            {
                alarm.ActivateAlarm();
            }
        }

        UpdateAlarmCount();

        Debug.Log(
            "[AlarmManager] Alarm system started.",
            this
        );
    }

    public void StopAlarmSystem()
    {
        if (!initialized)
            return;

        systemActive = false;

        // Desactivar todas las alarmas registradas.
        foreach (AlarmController alarm in alarms)
        {
            if (alarm != null)
            {
                alarm.DeactivateAlarm();
            }
        }

        UpdateAlarmCount();

        Debug.Log(
            "[AlarmManager] Alarm system stopped.",
            this
        );
    }

    private void UpdateAlarmCount()
    {
        activeAlarmCount = 0;

        foreach (AlarmController alarm in alarms)
        {
            if (alarm != null && alarm.IsAlarmActive)
            {
                activeAlarmCount++;
            }
        }
    }

    private void OnDisable()
    {
        if (initialized)
        {
            StopAlarmSystem();
        }
    }

    [ContextMenu("Test Start Alarm System")]
    private void TestStartAlarmSystem()
    {
        if (Application.isPlaying)
        {
            StartAlarmSystem();
        }
    }

    [ContextMenu("Test Stop Alarm System")]
    private void TestStopAlarmSystem()
    {
        if (Application.isPlaying)
        {
            StopAlarmSystem();
        }
    }
}
