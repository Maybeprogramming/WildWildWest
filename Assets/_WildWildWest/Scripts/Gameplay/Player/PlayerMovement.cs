using UnityEngine;
using WildWildWest.Core.Animation;
using WildWildWest.Core.Input;
using WildWildWest.Gameplay.Characters;

namespace WildWildWest.Gameplay.Player
{
    /// <summary>
    /// Turns movement intent into camera-relative motion and keeps the character
    /// facing where the camera looks, which is what makes aimed fire land where the
    /// crosshair points.
    /// </summary>
    [DisallowMultipleComponent]
    [AddComponentMenu("Wild Wild West/Player/Player Movement")]
    public sealed class PlayerMovement : MonoBehaviour
    {
        [SerializeField] private CharacterMotor motor;
        [SerializeField, Min(0f)] private float moveSpeed = 5f;
        [SerializeField, Min(0f)] private float turnSpeed = 900f;

        private IMoveInput input;
        private IAnimationDriver animationDriver = NullAnimationDriver.Instance;
        private Transform aimSource;

        public void Construct(IMoveInput input, IAnimationDriver animationDriver, Transform aimSource)
        {
            this.input = input;
            this.animationDriver = animationDriver ?? NullAnimationDriver.Instance;
            this.aimSource = aimSource;
        }

        private void Update()
        {
            if (input == null || motor == null) return;

            float deltaTime = Time.deltaTime;
            Vector2 request = Vector2.ClampMagnitude(input.Move, 1f);
            Vector3 direction = ToWorldDirection(request);

            motor.Move(direction * moveSpeed, deltaTime);
            FaceAimDirection(deltaTime);

            animationDriver.SetLocomotion(request.magnitude);
        }

        private Vector3 ToWorldDirection(Vector2 request)
        {
            if (request.sqrMagnitude < Mathf.Epsilon) return Vector3.zero;

            Vector3 forward = Flatten(aimSource != null ? aimSource.forward : transform.forward);
            Vector3 right = Flatten(aimSource != null ? aimSource.right : transform.right);

            return forward * request.y + right * request.x;
        }

        private void FaceAimDirection(float deltaTime)
        {
            if (aimSource == null) return;

            Vector3 forward = Flatten(aimSource.forward);
            if (forward.sqrMagnitude < Mathf.Epsilon) return;

            Quaternion desired = Quaternion.LookRotation(forward, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, desired, turnSpeed * deltaTime);
        }

        private static Vector3 Flatten(Vector3 direction) =>
            Vector3.ProjectOnPlane(direction, Vector3.up).normalized;
    }
}
