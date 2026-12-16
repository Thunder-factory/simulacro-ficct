
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class FireDamage : MonoBehaviour
{
    [Header("Damage Settings")]
    [SerializeField, Min(0f)]
    private float damagePerSecond = 15f;

    private FireSource fireSource;
    private BoxCollider damageZone;

    private void Awake()
    {
        // Obtener las referencias internas del incendio.
        fireSource = GetComponentInParent<FireSource>();
        damageZone = GetComponent<BoxCollider>();

        if (fireSource == null)
        {
            Debug.LogError(
                $"[FireDamage] FireSource not found: {gameObject.name}",
                this
            );

            enabled = false;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        ApplyFireContact(other);
    }

    private void OnTriggerStay(Collider other)
    {
        ApplyFireContact(other);
    }

    private void ApplyFireContact(Collider other)
    {
        // Verificar que el incendio este activo.
        if (!isActiveAndEnabled ||
            fireSource == null ||
            !fireSource.IsBurning ||
            !damageZone.enabled)
            return;

        // Buscar el controlador de quemadura del jugador.
        PlayerBurning playerBurning =
            other.GetComponentInParent<PlayerBurning>();

        if (playerBurning == null)
            return;

        // Renovar la quemadura mientras exista contacto.
        playerBurning.ApplyBurn(damagePerSecond);
    }
}
