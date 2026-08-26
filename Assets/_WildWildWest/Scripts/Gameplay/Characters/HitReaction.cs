using UnityEngine;
using WildWildWest.Core.Animation;

namespace WildWildWest.Gameplay.Characters
{
    /// <summary>
    /// Plays the hit animation whenever the attached health pool drops. Separate
    /// from death handling so the player and every enemy can reuse it unchanged.
    /// </summary>
    [DisallowMultipleComponent]
    [AddComponentMenu("Wild Wild West/Characters/Hit Reaction")]
    public sealed class HitReaction : MonoBehaviour
    {
        [SerializeField] private HealthComponent health;

        private IAnimationDriver animationDriver = NullAnimationDriver.Instance;
        private float lastKnownValue = float.MaxValue;

        public void Construct(IAnimationDriver animationDriver) =>
            this.animationDriver = animationDriver ?? NullAnimationDriver.Instance;

        private void Awake()
        {
            if (health == null) return;

            lastKnownValue = health.Health.Current;
            health.Health.Changed += OnHealthChanged;
        }

        private void OnDestroy()
        {
            if (health != null) health.Health.Changed -= OnHealthChanged;
        }

        private void OnHealthChanged(float current, float max)
        {
            bool decreased = current < lastKnownValue;
            lastKnownValue = current;

            if (decreased && current > 0f) animationDriver.PlayHit();
        }
    }
}
