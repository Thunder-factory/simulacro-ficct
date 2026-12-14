
using UnityEngine;
using UnityEngine.Events;

public class PlayerHealth : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SimulationManager simulationManager;

    [Header("Health Settings")]
    [SerializeField, Min(1f)]
    private float maxHealth = 100f;

    [Header("Runtime State")]
    [SerializeField] private float currentHealth;
    [SerializeField] private bool isDead;

    [Header("Events")]
    [SerializeField] private UnityEvent<float> onHealthChanged =
        new UnityEvent<float>();

    [SerializeField] private UnityEvent onDeath =
        new UnityEvent();

    public float MaxHealth => maxHealth;
    public float CurrentHealth => currentHealth;

    public float NormalizedHealth =>
        Mathf.Clamp01(currentHealth / maxHealth);

    public bool IsDead => isDead;

    public bool CanTakeDamage =>
        !isDead &&
        isActiveAndEnabled &&
        simulationManager != null &&
        simulationManager.CurrentState ==
            SimulationState.Emergency;

    private void Awake()
    {
        // Inicializar la salud del jugador.
        maxHealth = Mathf.Max(1f, maxHealth);
        currentHealth = maxHealth;
        isDead = false;

        // Verificar la referencia al gestor de simulacion.
        if (simulationManager == null)
        {
            Debug.LogError(
                "[PlayerHealth] SimulationManager not assigned.",
                this
            );
        }
    }

    private void Start()
    {
        // Notificar el estado inicial de la salud.
        onHealthChanged.Invoke(currentHealth);

        Debug.Log(
            $"[PlayerHealth] Initialized: {currentHealth}/{maxHealth} HP.",
            this
        );
    }

    public void TakeDamage(float amount)
    {
        // Permitir dano solamente durante la emergencia.
        if (!CanTakeDamage ||
            amount <= 0f ||
            float.IsNaN(amount) ||
            float.IsInfinity(amount))
            return;

        // Reducir la salud sin permitir valores negativos.
        currentHealth = Mathf.Max(
            0f,
            currentHealth - amount
        );

        // Registrar la muerte antes de notificar los eventos.
        bool died = currentHealth <= 0f;

        if (died)
        {
            isDead = true;
        }

        onHealthChanged.Invoke(currentHealth);

        if (died)
        {
            Die();
        }
    }

    private void Die()
    {
        Debug.Log(
            "[PlayerHealth] Player died.",
            this
        );

        onDeath.Invoke();
    }

    [ContextMenu("Test Take 20 Damage")]
    private void TestTakeDamage()
    {
        if (!Application.isPlaying)
            return;

        TakeDamage(20f);

        Debug.Log(
            $"[PlayerHealth] Current health: {currentHealth}/{maxHealth} HP.",
            this
        );
    }

    [ContextMenu("Test Fatal Damage")]
    private void TestFatalDamage()
    {
        if (Application.isPlaying)
        {
            TakeDamage(maxHealth);
        }
    }
}

