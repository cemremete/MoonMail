using UnityEngine;

namespace Moonmail
{
    public sealed class PlaceholderInteractable : MonoBehaviour, IInteractable
    {
        [SerializeField] private string interactionId = "placeholder";
        [SerializeField] private string prompt = "Interact";
        [SerializeField] private bool canInteract = true;

        private int interactionCount;
        private bool focused;

        public string InteractionId => interactionId;
        public string Prompt => prompt;
        public int InteractionCount => interactionCount;
        public bool IsFocused => focused;

        public void Configure(string newInteractionId, string newPrompt, bool enabled = true)
        {
            interactionId = newInteractionId;
            prompt = newPrompt;
            canInteract = enabled;
        }

        public bool CanInteract(InteractionContext context)
        {
            return canInteract;
        }

        public void Interact(InteractionContext context)
        {
            interactionCount++;
            Debug.Log($"[Moonmail Interaction] {interactionId} interacted by {context.Interactor.name}.", this);
        }

        public void FocusEntered(InteractionContext context)
        {
            focused = true;
        }

        public void FocusExited(InteractionContext context)
        {
            focused = false;
        }
    }
}
