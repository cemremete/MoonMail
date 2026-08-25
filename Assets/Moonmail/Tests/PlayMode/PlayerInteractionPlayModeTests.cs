using System.Collections;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.TestTools;

namespace Moonmail.Tests
{
    public sealed class PlayerInteractionPlayModeTests
    {
        [UnityTest]
        public IEnumerator MovementCanBeDisabledAndPaused()
        {
            var player = new GameObject("Player");
            player.AddComponent<CharacterController>();
            var movement = player.AddComponent<PlayerMovementController>();

            movement.SetMoveInput(Vector2.one);
            movement.SetMovementEnabled(false);
            yield return null;

            Assert.IsFalse(movement.IsMovementEnabled);
            Assert.AreEqual(Vector2.zero, movement.MoveInput);

            movement.SetMovementEnabled(true);
            movement.SetPaused(true);
            yield return null;

            Assert.IsFalse(movement.IsMovementEnabled);
            Object.Destroy(player);
        }

        [UnityTest]
        public IEnumerator InteractionControllerShowsOnePromptForBestTarget()
        {
            var player = new GameObject("Player");
            player.AddComponent<CharacterController>();
            player.AddComponent<PlayerMovementController>();
            var interaction = player.AddComponent<PlayerInteractionController>();
            var prompt = CreatePrompt();
            interaction.SetPromptUI(prompt);

            var farTarget = CreateInteractable("Far", new Vector3(1.8f, 0f, 0f), "far", "Far prompt");
            var nearTarget = CreateInteractable("Near", new Vector3(0.7f, 0f, 0f), "near", "Near prompt");

            yield return new WaitForFixedUpdate();
            yield return null;

            Assert.AreSame(nearTarget, interaction.FocusedTarget);
            Assert.IsTrue(prompt.IsVisible);
            Assert.AreEqual("Near prompt", prompt.CurrentPrompt);

            Object.Destroy(farTarget.gameObject);
            Object.Destroy(nearTarget.gameObject);
            Object.Destroy(prompt.gameObject);
            Object.Destroy(player);
        }

        [UnityTest]
        public IEnumerator InteractionControllerBlocksNestedDuplicateInteraction()
        {
            var player = new GameObject("Player");
            player.AddComponent<CharacterController>();
            player.AddComponent<PlayerMovementController>();
            var interaction = player.AddComponent<PlayerInteractionController>();
            var prompt = CreatePrompt();
            interaction.SetPromptUI(prompt);

            var targetObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
            targetObject.transform.position = new Vector3(0.6f, 0f, 0f);
            var target = targetObject.AddComponent<NestedInteractable>();
            target.Controller = interaction;

            yield return new WaitForFixedUpdate();
            yield return null;

            Assert.IsTrue(interaction.TryInteract());
            Assert.AreEqual(1, target.InteractCount);
            Assert.IsFalse(target.NestedCallSucceeded);

            Object.Destroy(targetObject);
            Object.Destroy(prompt.gameObject);
            Object.Destroy(player);
        }

        private static InteractionPromptUI CreatePrompt()
        {
            var promptObject = new GameObject("Prompt");
            promptObject.AddComponent<CanvasGroup>();
            var textObject = new GameObject("Text");
            textObject.transform.SetParent(promptObject.transform);
            textObject.AddComponent<TextMeshProUGUI>();
            var prompt = promptObject.AddComponent<InteractionPromptUI>();
            return prompt;
        }

        private static PlaceholderInteractable CreateInteractable(string name, Vector3 position, string id, string prompt)
        {
            var targetObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
            targetObject.name = name;
            targetObject.transform.position = position;
            var interactable = targetObject.AddComponent<PlaceholderInteractable>();
            interactable.Configure(id, prompt);
            return interactable;
        }

        private sealed class NestedInteractable : MonoBehaviour, IInteractable
        {
            public PlayerInteractionController Controller;
            public int InteractCount;
            public bool NestedCallSucceeded;

            public string InteractionId => "nested";
            public string Prompt => "Nested";

            public bool CanInteract(InteractionContext context)
            {
                return true;
            }

            public void Interact(InteractionContext context)
            {
                InteractCount++;
                NestedCallSucceeded = Controller.TryInteract();
            }

            public void FocusEntered(InteractionContext context)
            {
            }

            public void FocusExited(InteractionContext context)
            {
            }
        }
    }
}
