using UnityEngine;

namespace Moonmail
{
    public sealed class MoonmailCharacterAnimatorBridge : MonoBehaviour, IMoonmailAnimator
    {
        [SerializeField] private Animator animator;
        [SerializeField] private string speedParameter = "Speed";
        [SerializeField] private string groundedParameter = "Grounded";

        public void SetMovement(float normalizedSpeed, bool isGrounded)
        {
            if (animator == null)
            {
                return;
            }

            animator.SetFloat(speedParameter, normalizedSpeed);
            animator.SetBool(groundedParameter, isGrounded);
        }
    }
}
