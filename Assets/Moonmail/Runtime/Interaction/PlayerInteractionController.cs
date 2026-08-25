using System.Collections.Generic;
using UnityEngine;

namespace Moonmail
{
    public sealed class PlayerInteractionController : MonoBehaviour
    {
        [SerializeField] private float interactionRadius = 2.1f;
        [SerializeField] private LayerMask interactionMask = ~0;
        [SerializeField] private InteractionPromptUI promptUI;
        [SerializeField] private PlayerMovementController movementController;

        private readonly Collider[] overlapResults = new Collider[24];
        private IInteractable focusedTarget;
        private bool interactionInProgress;
        private bool inputEnabled = true;

        public IInteractable FocusedTarget => focusedTarget;
        public bool InteractionInProgress => interactionInProgress;

        private void Reset()
        {
            movementController = GetComponent<PlayerMovementController>();
        }

        private void Awake()
        {
            if (movementController == null)
            {
                movementController = GetComponent<PlayerMovementController>();
            }
        }

        private void OnDisable()
        {
            SetFocusedTarget(null);
            promptUI?.Hide();
        }

        private void Update()
        {
            if (!inputEnabled || interactionInProgress)
            {
                promptUI?.Hide();
                return;
            }

            var context = CreateContext();
            SetFocusedTarget(FindBestTarget(context), context);

            if (focusedTarget != null)
            {
                promptUI?.Show(focusedTarget.Prompt);
            }
            else
            {
                promptUI?.Hide();
            }
        }

        public void SetPromptUI(InteractionPromptUI ui)
        {
            promptUI = ui;
        }

        public void SetInputEnabled(bool enabled)
        {
            inputEnabled = enabled;
            if (!enabled)
            {
                SetFocusedTarget(null);
                promptUI?.Hide();
            }
        }

        public bool TryInteract()
        {
            if (!inputEnabled || interactionInProgress || focusedTarget == null)
            {
                return false;
            }

            var context = CreateContext();
            if (!focusedTarget.CanInteract(context))
            {
                return false;
            }

            interactionInProgress = true;
            movementController?.SetMovementLocked(true);

            try
            {
                focusedTarget.Interact(context);
                return true;
            }
            finally
            {
                interactionInProgress = false;
                movementController?.SetMovementLocked(false);
            }
        }

        private IInteractable FindBestTarget(InteractionContext context)
        {
            var count = Physics.OverlapSphereNonAlloc(transform.position, interactionRadius, overlapResults, interactionMask, QueryTriggerInteraction.Collide);
            IInteractable bestTarget = null;
            var bestScore = float.MaxValue;
            var seen = new HashSet<IInteractable>();

            for (var i = 0; i < count; i++)
            {
                var candidate = overlapResults[i] != null
                    ? overlapResults[i].GetComponentInParent<IInteractable>()
                    : null;

                if (candidate == null || !seen.Add(candidate) || !candidate.CanInteract(context))
                {
                    continue;
                }

                var candidateTransform = (candidate as Component)?.transform;
                if (candidateTransform == null)
                {
                    continue;
                }

                var toCandidate = candidateTransform.position - transform.position;
                var distanceScore = toCandidate.sqrMagnitude;
                var facingScore = Vector3.Dot(transform.forward, toCandidate.normalized);
                var score = distanceScore - facingScore;

                if (score < bestScore)
                {
                    bestScore = score;
                    bestTarget = candidate;
                }
            }

            return bestTarget;
        }

        private void SetFocusedTarget(IInteractable target)
        {
            SetFocusedTarget(target, CreateContext());
        }

        private void SetFocusedTarget(IInteractable target, InteractionContext context)
        {
            if (ReferenceEquals(focusedTarget, target))
            {
                return;
            }

            focusedTarget?.FocusExited(context);
            focusedTarget = target;
            focusedTarget?.FocusEntered(context);
        }

        private InteractionContext CreateContext()
        {
            return new InteractionContext(gameObject, transform);
        }
    }
}
