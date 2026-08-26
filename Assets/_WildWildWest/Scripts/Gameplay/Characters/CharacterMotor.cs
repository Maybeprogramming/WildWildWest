using UnityEngine;

namespace WildWildWest.Gameplay.Characters
{
    /// <summary>
    /// Translates a character through a <see cref="CharacterController"/> and owns
    /// vertical motion. Deciding <em>where</em> to move is somebody else's job.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CharacterController))]
    [AddComponentMenu("Wild Wild West/Characters/Character Motor")]
    public sealed class CharacterMotor : MonoBehaviour
    {
        private const float GroundedVerticalSpeed = -2f;

        [SerializeField, Min(0f)] private float gravity = 25f;

        private CharacterController controller;
        private float verticalSpeed;

        public bool IsGrounded => controller != null && controller.isGrounded;

        /// <summary>Applies a planar velocity for this frame plus accumulated gravity.</summary>
        public void Move(Vector3 planarVelocity, float deltaTime)
        {
            if (controller == null || deltaTime <= 0f) return;

            verticalSpeed = IsGrounded
                ? GroundedVerticalSpeed
                : verticalSpeed - gravity * deltaTime;

            Vector3 velocity = new Vector3(planarVelocity.x, verticalSpeed, planarVelocity.z);
            controller.Move(velocity * deltaTime);
        }

        /// <summary>Moves the character without physics, used on respawn.</summary>
        public void Teleport(Vector3 position)
        {
            if (controller == null) return;

            controller.enabled = false;
            transform.position = position;
            controller.enabled = true;
            verticalSpeed = 0f;
        }

        private void Awake() => controller = GetComponent<CharacterController>();
    }
}
