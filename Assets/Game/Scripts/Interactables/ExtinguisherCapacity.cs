
using UnityEngine;

[RequireComponent(typeof(FireExtinguisher))]
[DefaultExecutionOrder(75)]
public class ExtinguisherCapacity : MonoBehaviour
{
    [Header("Capacity Settings")]
    [SerializeField, Min(1f)]
    private float maxCapacity = 100f;

    [SerializeField, Min(0.1f)]
    private float consumptionPerSecond = 10f;

    [Header("Runtime State")]
    [SerializeField]
    private float currentCapacity;

    [SerializeField]
    private bool isEmpty;

    private FireExtinguisher extinguisher;

    public float MaxCapacity => maxCapacity;

    public float CurrentCapacity => currentCapacity;

    public float NormalizedCapacity =>
        Mathf.Clamp01(currentCapacity / maxCapacity);

    public bool IsEmpty => isEmpty;

    public bool HasCapacity => currentCapacity > 0f;

    public float RemainingSprayTime =>
        currentCapacity / consumptionPerSecond;

    private void Awake()
    {
        extinguisher =
            GetComponent<FireExtinguisher>();

        maxCapacity = Mathf.Max(1f, maxCapacity);

        consumptionPerSecond =
            Mathf.Max(0.1f, consumptionPerSecond);

        // Cada extintor comienza con carga completa.
        currentCapacity = maxCapacity;
        isEmpty = false;
    }

    private void LateUpdate()
    {
        if (extinguisher == null ||
            !extinguisher.IsEquipped ||
            !extinguisher.IsSpraying)
        {
            return;
        }

        ConsumeCapacity(Time.deltaTime);
    }

    private void ConsumeCapacity(float duration)
    {
        if (isEmpty || duration <= 0f)
            return;

        // Consumir carga durante toda la descarga.
        float consumption =
            consumptionPerSecond * duration;

        currentCapacity = Mathf.Max(
            0f,
            currentCapacity - consumption
        );

        if (currentCapacity <= 0f)
        {
            currentCapacity = 0f;
            isEmpty = true;

            extinguisher.StopSpraying();

            Debug.Log(
                $"[ExtinguisherCapacity] {name} is empty.",
                this
            );
        }
    }
}

