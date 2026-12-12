
using System.Collections.Generic;
using UnityEngine;

public class FireManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform fireSourcesContainer;
    [SerializeField] private FireSource[] initialFireSources;

    [Header("Spread Settings")]
    [SerializeField] private bool enableSpread = true;
    [SerializeField, Min(0.1f)] private float spreadInterval = 15f;
    [SerializeField, Min(0f)] private float spreadRadius = 6f;
    [SerializeField, Min(1)] private int maxActiveFires = 5;
    [SerializeField] private LayerMask spreadBlockingLayers = ~0;

    [Header("Runtime State")]
    [SerializeField] private bool systemActive;
    [SerializeField] private int totalFireCount;
    [SerializeField] private int activeFireCount;

    private FireSource[] fireSources;
    private float spreadTimer;
    private bool initialized;

    public bool SystemActive => systemActive;
    public int TotalFireCount => totalFireCount;
    public int ActiveFireCount => activeFireCount;

    private void Awake()
    {
        systemActive = false;
        spreadTimer = 0f;

        if (fireSourcesContainer == null)
        {
            Debug.LogError(
                "[FireManager] FireSources container not assigned.",
                this
            );

            enabled = false;
            return;
        }

        fireSources = fireSourcesContainer
            .GetComponentsInChildren<FireSource>();

        totalFireCount = fireSources.Length;
        activeFireCount = 0;

        initialized = true;

        Debug.Log(
            $"[FireManager] Registered {totalFireCount} fire sources.",
            this
        );
    }

    private void Update()
    {
        if (!initialized)
            return;

        UpdateFireCount();

        if (!systemActive || !enableSpread)
            return;

        if (activeFireCount == 0 ||
            activeFireCount >= maxActiveFires)
            return;

        spreadTimer += Time.deltaTime;

        if (spreadTimer >= spreadInterval)
        {
            spreadTimer = 0f;
            TrySpreadFire();
        }
    }

    public void StartFireSystem()
    {
        if (!initialized ||
            !isActiveAndEnabled ||
            systemActive)
            return;

        systemActive = true;
        spreadTimer = 0f;

        UpdateFireCount();

        if (initialFireSources != null)
        {
            foreach (FireSource source in initialFireSources)
            {
                if (source == null ||
                    !source.transform.IsChildOf(fireSourcesContainer))
                    continue;

                if (activeFireCount >= maxActiveFires)
                    break;

                source.Ignite();
                UpdateFireCount();
            }
        }

        Debug.Log("[FireManager] Fire system started.", this);

        if (activeFireCount == 0)
        {
            Debug.LogWarning(
                "[FireManager] No initial fires are burning.",
                this
            );
        }
    }

    private void TrySpreadFire()
    {
        List<FireSource> candidates = new List<FireSource>();

        foreach (FireSource source in fireSources)
        {
            if (source == null || !source.IsBurning)
                continue;

            foreach (FireSource target in fireSources)
            {
                if (target == null ||
                    target.IsBurning ||
                    !target.isActiveAndEnabled ||
                    source == target ||
                    candidates.Contains(target))
                    continue;

                if (CanSpread(source, target))
                {
                    candidates.Add(target);
                }
            }
        }

        if (candidates.Count == 0)
            return;

        int index = Random.Range(0, candidates.Count);

        FireSource selected = candidates[index];
        selected.Ignite();

        UpdateFireCount();

        if (selected.IsBurning)
        {
            Debug.Log(
                $"[FireManager] Fire spread to {selected.name}.",
                this
            );
        }
    }

    private bool CanSpread(
        FireSource source,
        FireSource target)
    {
        Vector3 origin =
            source.transform.position + Vector3.up;

        Vector3 destination =
            target.transform.position + Vector3.up;

        // No propagar directamente entre pisos.
        if (Mathf.Abs(origin.y - destination.y) > 0.5f)
            return false;

        float distance = Vector3.Distance(
            origin,
            destination
        );

        if (distance > spreadRadius)
            return false;

        // Las paredes y otros colliders bloquean la propagacion.
        bool blocked = Physics.Linecast(
            origin,
            destination,
            spreadBlockingLayers,
            QueryTriggerInteraction.Ignore
        );

        return !blocked;
    }

    private void UpdateFireCount()
    {
        activeFireCount = 0;

        foreach (FireSource source in fireSources)
        {
            if (source != null && source.IsBurning)
            {
                activeFireCount++;
            }
        }
    }

    public void StopSpread()
    {
        enableSpread = false;

        Debug.Log("[FireManager] Fire spread stopped.", this);
    }

    public void ExtinguishAll()
    {
        if (!initialized)
            return;

        systemActive = false;
        spreadTimer = 0f;

        foreach (FireSource source in fireSources)
        {
            if (source != null)
            {
                source.Extinguish();
            }
        }

        UpdateFireCount();

        Debug.Log("[FireManager] All fires extinguished.", this);
    }

    private void OnDisable()
    {
        systemActive = false;
        spreadTimer = 0f;
    }

    [ContextMenu("Test Start Fire System")]
    private void TestStartFireSystem()
    {
        if (Application.isPlaying)
        {
            StartFireSystem();
        }
    }

    [ContextMenu("Test Extinguish All")]
    private void TestExtinguishAll()
    {
        if (Application.isPlaying)
        {
            ExtinguishAll();
        }
    }
}
