using System;
using UnityEngine;
using WildWildWest.Core.Animation;
using WildWildWest.Gameplay.Characters;

namespace WildWildWest.Gameplay.Enemies
{
    /// <summary>
    /// Turns a dead enemy into a harmless corpse: stops movement, disables the
    /// hitbox and plays the death animation. Returning the instance to the pool is
    /// the spawner's decision, announced through <see cref="Died"/>.
    /// </summary>
    [DisallowMultipleComponent]
    [AddComponentMenu("Wild Wild West/Enemies/Enemy Death Handler")]
    public sealed class EnemyDeathHandler : MonoBehaviour
    {
        [SerializeField] private HealthComponent health;
        [SerializeField] private NavMeshChaser chaser;
        [SerializeField] private Collider hitbox;
        [SerializeField] private Behaviour[] disableOnDeath = Array.Empty<Behaviour>();

        private IAnimationDriver animationDriver = NullAnimationDriver.Instance;
        private bool isSubscribed;

        public event Action<EnemyDeathHandler> Died;

        public void Construct(IAnimationDriver animationDriver)
        {
            this.animationDriver = animationDriver ?? NullAnimationDriver.Instance;

            Subscribe();
        }

        /// <summary>Re-arms the enemy after it has been taken from the pool.</summary>
        public void Revive()
        {
            if (hitbox != null) hitbox.enabled = true;

            foreach (Behaviour behaviour in disableOnDeath)
            {
                if (behaviour != null) behaviour.enabled = true;
            }
        }

        private void Subscribe()
        {
            if (isSubscribed || health == null) return;

            health.Health.Died += OnDied;
            isSubscribed = true;
        }

        private void OnDestroy()
        {
            if (isSubscribed && health != null) health.Health.Died -= OnDied;
        }

        private void OnDied()
        {
            if (chaser != null) chaser.Stop();
            if (hitbox != null) hitbox.enabled = false;

            foreach (Behaviour behaviour in disableOnDeath)
            {
                if (behaviour != null) behaviour.enabled = false;
            }

            animationDriver.PlayDeath();
            Died?.Invoke(this);
        }
    }
}
