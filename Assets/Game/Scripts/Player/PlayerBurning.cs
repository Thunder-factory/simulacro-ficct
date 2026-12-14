
using UnityEngine;

[RequireComponent(typeof(PlayerHealth))]
public class PlayerBurning : MonoBehaviour
{
    [Header("Burning Settings")]
    [SerializeField, Min(0.1f)]
    private float burningDuration = 2f;

    [Header("Runtime State")]
    [SerializeField] private bool isBurning;
    [SerializeField] private float remainingBurnTime;
    [SerializeField] private float currentDamagePerSecond;

    private PlayerHealth playerHealth;

    public bool IsBurning => isBurning;
    public float RemainingBurnTime => remainingBurnTime;

    private void Awake()
    {
        playerHealth = GetComponent<PlayerHealth>();

        ClearBurn();
    }

    private void Update()
    {
        // Detener la quemadura fuera de una emergencia.
        if (!playerHealth.CanTakeDamage)
        {
            ClearBurn();
            return;
        }

        if (!isBurning)
            return;

        // Limitar el ultimo intervalo de dano al tiempo restante.
        float damageTime = Mathf.Min(
            Time.deltaTime,
            remainingBurnTime
        );

        float damage = currentDamagePerSecond * damageTime;

        playerHealth.TakeDamage(damage);

        remainingBurnTime = Mathf.Max(
            0f,
            remainingBurnTime - damageTime
        );

        // Finalizar la quemadura cuando termine el temporizador.
        if (remainingBurnTime <= 0f || playerHealth.IsDead)
        {
            ClearBurn();
        }
    }

    public void ApplyBurn(float damagePerSecond)
    {
        // Ignorar solicitudes invalidas.
        if (!isActiveAndEnabled ||
            !playerHealth.CanTakeDamage ||
            damagePerSecond <= 0f ||
            float.IsNaN(damagePerSecond) ||
            float.IsInfinity(damagePerSecond))
            return;

        if (!isBurning)
        {
            Debug.Log(
                "[PlayerBurning] Player started burning.",
                this
            );
        }

        isBurning = true;

        // Renovar la duracion sin acumular multiples quemaduras.
        remainingBurnTime = burningDuration;
        currentDamagePerSecond = damagePerSecond;
    }

    public void ClearBurn()
    {
        bool wasBurning = isBurning;

        isBurning = false;
        remainingBurnTime = 0f;
        currentDamagePerSecond = 0f;

        if (wasBurning)
        {
            Debug.Log(
                "[PlayerBurning] Burning effect ended.",
                this
            );
        }
    }

    private void OnDisable()
    {
        ClearBurn();
    }

    [ContextMenu("Test Apply Burn")]
    private void TestApplyBurn()
    {
        if (Application.isPlaying)
        {
            ApplyBurn(15f);
        }
    }

    [ContextMenu("Test Clear Burn")]
    private void TestClearBurn()
    {
        if (Application.isPlaying)
        {
            ClearBurn();
        }
    }
}

