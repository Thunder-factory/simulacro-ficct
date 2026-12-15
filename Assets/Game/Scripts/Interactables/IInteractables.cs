
public interface IInteractable
{
    // Texto que se mostrara al jugador.
    string InteractionPrompt { get; }

    // Determinar si el objeto permite interaccion.
    bool CanInteract(PlayerInteraction interactor);

    // Ejecutar el comportamiento del objeto.
    void Interact(PlayerInteraction interactor);
}

