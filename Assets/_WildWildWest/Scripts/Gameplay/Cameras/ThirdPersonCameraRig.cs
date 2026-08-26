using UnityEngine;
using WildWildWest.Core.Input;

namespace WildWildWest.Gameplay.Cameras
{
    /// <summary>
    /// Orbit camera behind the player. The rig transform carries the aim direction,
    /// so weapons can raycast straight from <see cref="AimSource"/> and hit exactly
    /// what the crosshair covers.
    /// </summary>
    [DisallowMultipleComponent]
    [AddComponentMenu("Wild Wild West/Cameras/Third Person Camera Rig")]
    public sealed class ThirdPersonCameraRig : MonoBehaviour
    {
        private const float CollisionProbeRadius = 0.2f;

        [SerializeField] private Transform cameraTransform;
        [SerializeField] private Vector3 targetOffset = new Vector3(0f, 1.6f, 0f);
        [SerializeField, Min(0.5f)] private float distance = 4.5f;
        [SerializeField, Min(0f)] private float sensitivity = 0.15f;
        [SerializeField] private float minPitch = -35f;
        [SerializeField] private float maxPitch = 65f;
        [SerializeField] private LayerMask obstacleMask;

        private IMoveInput input;
        private Transform target;
        private float yaw;
        private float pitch;

        /// <summary>Transform weapons aim along. Identical to the camera itself.</summary>
        public Transform AimSource => cameraTransform != null ? cameraTransform : transform;

        public void Construct(IMoveInput input, Transform target)
        {
            this.input = input;
            this.target = target;

            if (target != null) yaw = target.eulerAngles.y;
        }

        private void LateUpdate()
        {
            if (input == null || target == null) return;

            Vector2 look = input.Look * sensitivity;
            yaw += look.x;
            pitch = Mathf.Clamp(pitch - look.y, minPitch, maxPitch);

            Vector3 pivot = target.position + targetOffset;
            transform.SetPositionAndRotation(pivot, Quaternion.Euler(pitch, yaw, 0f));

            if (cameraTransform == null) return;

            cameraTransform.localPosition = new Vector3(0f, 0f, -ResolveDistance(pivot));
            cameraTransform.localRotation = Quaternion.identity;
        }

        private float ResolveDistance(Vector3 pivot)
        {
            bool blocked = Physics.SphereCast(
                pivot,
                CollisionProbeRadius,
                -transform.forward,
                out RaycastHit hit,
                distance,
                obstacleMask,
                QueryTriggerInteraction.Ignore);

            return blocked ? Mathf.Max(CollisionProbeRadius, hit.distance) : distance;
        }
    }
}
