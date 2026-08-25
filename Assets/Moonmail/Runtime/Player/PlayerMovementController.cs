using UnityEngine;

namespace Moonmail
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerMovementController : MonoBehaviour
    {
        [SerializeField] private CharacterController characterController;
        [SerializeField] private Transform cameraTransform;
        [SerializeField] private float moveSpeed = 3.2f;
        [SerializeField] private float rotationSmoothTime = 0.16f;
        [SerializeField] private float gravity = -18f;

        private Vector2 moveInput;
        private float verticalVelocity;
        private float rotationVelocity;
        private bool movementEnabled = true;
        private bool movementLocked;
        private bool paused;
        private IMoonmailAnimator animatorBridge;

        public bool IsMovementEnabled => movementEnabled && !movementLocked && !paused;
        public Vector2 MoveInput => moveInput;

        private void Reset()
        {
            characterController = GetComponent<CharacterController>();
        }

        private void Awake()
        {
            if (characterController == null)
            {
                characterController = GetComponent<CharacterController>();
            }

            var behaviours = GetComponentsInChildren<MonoBehaviour>();
            for (var i = 0; i < behaviours.Length; i++)
            {
                if (behaviours[i] is IMoonmailAnimator candidate)
                {
                    animatorBridge = candidate;
                    break;
                }
            }
        }

        private void Update()
        {
            var isGrounded = characterController.isGrounded;
            if (isGrounded && verticalVelocity < 0f)
            {
                verticalVelocity = -1.5f;
            }

            verticalVelocity += gravity * Time.deltaTime;

            var planarMotion = Vector3.zero;
            if (IsMovementEnabled && moveInput.sqrMagnitude > 0.001f)
            {
                var inputDirection = new Vector3(moveInput.x, 0f, moveInput.y).normalized;
                var reference = cameraTransform != null ? cameraTransform : transform;
                var forward = Vector3.ProjectOnPlane(reference.forward, Vector3.up).normalized;
                var right = Vector3.ProjectOnPlane(reference.right, Vector3.up).normalized;

                if (forward.sqrMagnitude < 0.001f)
                {
                    forward = Vector3.forward;
                }

                var desiredDirection = (forward * inputDirection.z + right * inputDirection.x).normalized;
                planarMotion = desiredDirection * moveSpeed;

                var targetAngle = Mathf.Atan2(desiredDirection.x, desiredDirection.z) * Mathf.Rad2Deg;
                var smoothedAngle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref rotationVelocity, rotationSmoothTime);
                transform.rotation = Quaternion.Euler(0f, smoothedAngle, 0f);
            }

            var velocity = planarMotion + Vector3.up * verticalVelocity;
            characterController.Move(velocity * Time.deltaTime);
            animatorBridge?.SetMovement(planarMotion.magnitude / Mathf.Max(moveSpeed, 0.01f), characterController.isGrounded);
        }

        public void SetMoveInput(Vector2 input)
        {
            moveInput = Vector2.ClampMagnitude(input, 1f);
        }

        public void SetCameraTransform(Transform newCameraTransform)
        {
            cameraTransform = newCameraTransform;
        }

        public void SetMovementEnabled(bool enabled)
        {
            movementEnabled = enabled;
            if (!enabled)
            {
                moveInput = Vector2.zero;
            }
        }

        public void SetMovementLocked(bool locked)
        {
            movementLocked = locked;
            if (locked)
            {
                moveInput = Vector2.zero;
            }
        }

        public void SetPaused(bool isPaused)
        {
            paused = isPaused;
            if (isPaused)
            {
                moveInput = Vector2.zero;
            }
        }
    }
}
