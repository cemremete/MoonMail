using UnityEngine;
using UnityEngine.InputSystem;

namespace Moonmail
{
    [RequireComponent(typeof(PlayerInput))]
    public sealed class PlayerInputController : MonoBehaviour
    {
        [SerializeField] private PlayerInput playerInput;
        [SerializeField] private PlayerMovementController movementController;
        [SerializeField] private PlayerInteractionController interactionController;

        private InputAction moveAction;
        private InputAction interactAction;
        private InputAction journalAction;
        private InputAction pauseAction;
        private InputAction cancelAction;
        private InputAction submitAction;
        private bool paused;

        public bool IsPaused => paused;

        private void Reset()
        {
            playerInput = GetComponent<PlayerInput>();
            movementController = GetComponent<PlayerMovementController>();
            interactionController = GetComponent<PlayerInteractionController>();
        }

        private void Awake()
        {
            if (playerInput == null)
            {
                playerInput = GetComponent<PlayerInput>();
            }

            if (movementController == null)
            {
                movementController = GetComponent<PlayerMovementController>();
            }

            if (interactionController == null)
            {
                interactionController = GetComponent<PlayerInteractionController>();
            }

            BindActions();
        }

        private void OnEnable()
        {
            EnableActions(true);
        }

        private void OnDisable()
        {
            EnableActions(false);
        }

        private void BindActions()
        {
            var actions = playerInput.actions;
            if (actions == null)
            {
                Debug.LogError("[Moonmail Input] PlayerInput has no InputActionAsset.", this);
                return;
            }

            moveAction = actions.FindAction("Move", true);
            interactAction = actions.FindAction("Interact", true);
            journalAction = actions.FindAction("Journal", true);
            pauseAction = actions.FindAction("Pause", true);
            cancelAction = actions.FindAction("Cancel", true);
            submitAction = actions.FindAction("Submit", true);

            moveAction.performed += OnMove;
            moveAction.canceled += OnMove;
            interactAction.performed += OnInteract;
            pauseAction.performed += OnPause;
            cancelAction.performed += OnCancel;
        }

        private void EnableActions(bool enabled)
        {
            var actions = playerInput != null ? playerInput.actions : null;
            if (actions == null)
            {
                return;
            }

            if (enabled)
            {
                actions.Enable();
            }
            else
            {
                actions.Disable();
            }
        }

        private void OnMove(InputAction.CallbackContext context)
        {
            movementController?.SetMoveInput(paused ? Vector2.zero : context.ReadValue<Vector2>());
        }

        private void OnInteract(InputAction.CallbackContext context)
        {
            if (!paused)
            {
                interactionController?.TryInteract();
            }
        }

        private void OnPause(InputAction.CallbackContext context)
        {
            SetPaused(!paused);
        }

        private void OnCancel(InputAction.CallbackContext context)
        {
            if (paused)
            {
                SetPaused(false);
            }
        }

        public void SetPaused(bool isPaused)
        {
            paused = isPaused;
            movementController?.SetPaused(isPaused);
            interactionController?.SetInputEnabled(!isPaused);

            if (isPaused)
            {
                movementController?.SetMoveInput(Vector2.zero);
            }
        }

        public bool HasActionBindings()
        {
            return moveAction != null
                && interactAction != null
                && journalAction != null
                && pauseAction != null
                && cancelAction != null
                && submitAction != null;
        }
    }
}
