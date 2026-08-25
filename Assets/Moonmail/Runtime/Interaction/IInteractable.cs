namespace Moonmail
{
    public interface IInteractable
    {
        string InteractionId { get; }
        string Prompt { get; }
        bool CanInteract(InteractionContext context);
        void Interact(InteractionContext context);
        void FocusEntered(InteractionContext context);
        void FocusExited(InteractionContext context);
    }
}
