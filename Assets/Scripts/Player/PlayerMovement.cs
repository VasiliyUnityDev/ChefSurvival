using SurvivalGame.Data;
using UnityEngine;

namespace SurvivalGame.Player
{
    /// <summary>Chef movement. Speed depends on how far the joystick is pushed (0..1).</summary>
    [RequireComponent(typeof(CharacterController))]
    public class PlayerMovement : MonoBehaviour
    {
        [SerializeField] private PlayerConfig config;

        private CharacterController controller;
        private IMoveInput input;
        private Transform view;
        private float verticalSpeed;

        public Vector3 Velocity { get; private set; }
        public float Input01 { get; private set; }

        private void Awake() => controller = GetComponent<CharacterController>();

        public void Init(IMoveInput moveInput, Transform cameraTransform)
        {
            input = moveInput;
            view = cameraTransform;
        }

        private void Update()
        {
            Vector2 move = input != null ? Vector2.ClampMagnitude(input.Move, 1f) : Vector2.zero;
            Input01 = move.magnitude;

            float speed = config.maxMoveSpeed * Mathf.Clamp01(config.speedByInput.Evaluate(Input01));
            Velocity = Input01 > 0f ? ToWorld(move / Input01) * speed : Vector3.zero;

            verticalSpeed = controller.isGrounded ? -1f : verticalSpeed + Physics.gravity.y * Time.deltaTime;
            controller.Move((Velocity + Vector3.up * verticalSpeed) * Time.deltaTime);
        }

        private Vector3 ToWorld(Vector2 dir)
        {
            if (view == null) return new Vector3(dir.x, 0f, dir.y);
            Vector3 forward = Vector3.ProjectOnPlane(view.forward, Vector3.up).normalized;
            Vector3 right = Vector3.ProjectOnPlane(view.right, Vector3.up).normalized;
            return (right * dir.x + forward * dir.y).normalized;
        }
    }
}
