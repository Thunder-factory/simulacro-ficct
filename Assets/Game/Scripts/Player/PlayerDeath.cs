
using UnityEngine;

[RequireComponent(typeof(PlayerHealth))]
public class PlayerDeath : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private FirstPersonController playerController;

    [SerializeField]
    private PlayerBurning playerBurning;

    [SerializeField]
    private PlayerSmokeDamage playerSmokeDamage;

    [Header("Runtime State")]
    [SerializeField]
    private bool deathHandled;

    private PlayerHealth playerHealth;
    private bool initialized;

    public bool DeathHandled => deathHandled;

    private void Awake()
    {
        playerHealth = GetComponent<PlayerHealth>();

        // Validar las referencias del jugador.
        if (playerController == null ||
            playerBurning == null ||
            playerSmokeDamage == null)
        {
            Debug.LogError(
                "[PlayerDeath] Missing references.",
                this
            );

            enabled = false;
            return;
        }

        deathHandled = false;
        initialized = true;
    }

    public void HandleDeath()
    {
        // Evitar procesar la muerte varias veces.
        if (!initialized ||
            deathHandled ||
            !playerHealth.IsDead)
            return;

        deathHandled = true;

        DisablePlayerControl();
        StopDamageEffects();
        ReleaseCursor();

        Debug.Log(
            "[PlayerDeath] Player controls disabled.",
            this
        );
    }

    private void DisablePlayerControl()
    {
        // Deshabilitar movimiento, camara e input.
        playerController.enabled = false;
    }

    private void StopDamageEffects()
    {
        // Limpiar y detener la quemadura.
        playerBurning.ClearBurn();
        playerBurning.enabled = false;

        // Detener la exposicion al humo.
        playerSmokeDamage.enabled = false;
    }

    private void ReleaseCursor()
    {
        // Permitir la interaccion con la futura interfaz.
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}

