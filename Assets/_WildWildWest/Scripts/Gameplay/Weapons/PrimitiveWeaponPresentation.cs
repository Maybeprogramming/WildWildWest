using UnityEngine;

namespace WildWildWest.Gameplay.Weapons
{
    /// <summary>
    /// Placeholder attack feedback built from a <see cref="LineRenderer"/> tracer and
    /// an optional particle burst. Swapping in the real muzzle flash and impact VFX
    /// means writing another <see cref="IWeaponPresentation"/>, not editing weapons.
    /// </summary>
    [DisallowMultipleComponent]
    [AddComponentMenu("Wild Wild West/Weapons/Primitive Weapon Presentation")]
    public sealed class PrimitiveWeaponPresentation : MonoBehaviour, IWeaponPresentation
    {
        [SerializeField] private LineRenderer tracer;
        [SerializeField, Min(0f)] private float tracerDuration = 0.04f;
        [SerializeField] private ParticleSystem impactEffect;

        private float tracerHideTime;

        public void PlayShot(Vector3 from, Vector3 to)
        {
            if (tracer == null) return;

            tracer.positionCount = 2;
            tracer.SetPosition(0, from);
            tracer.SetPosition(1, to);
            tracer.enabled = true;
            tracerHideTime = Time.time + tracerDuration;
        }

        public void PlayImpact(Vector3 point, Vector3 normal)
        {
            if (impactEffect == null) return;

            impactEffect.transform.SetPositionAndRotation(point, Quaternion.LookRotation(normal));
            impactEffect.Play();
        }

        private void Awake()
        {
            if (tracer != null) tracer.enabled = false;
        }

        private void Update()
        {
            if (tracer == null || !tracer.enabled) return;
            if (Time.time < tracerHideTime) return;

            tracer.enabled = false;
        }
    }
}
