
using UnityEngine;

public class InteractionTest : MonoBehaviour, IInteractable
{
    [Header("Interaction Settings")]
    [SerializeField]
    private string interactionPrompt = "Interact";

    [SerializeField]
    private bool interactionEnabled = true;

    [Header("Runtime State")]
    [SerializeField]
    private int interactionCount;

    public string InteractionPrompt =>
        interactionPrompt;

    public bool CanInteract(PlayerInteraction interactor)
    {
        return interactionEnabled &&
               isActiveAndEnabled;
    }

    public void Interact(PlayerInteraction interactor)
    {
        if (!CanInteract(interactor))
            return;

        interactionCount++;

        Debug.Log(
            $"[InteractionTest] {name} interacted with. " +
            $"Count: {interactionCount}.",
            this
        );
    }
}

