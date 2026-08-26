using System;
using UnityEngine;
using WildWildWest.Core.Animation;
using WildWildWest.Gameplay.Characters;

namespace WildWildWest.Gameplay.Player
{
    /// <summary>
    /// Reacts to the player's health reaching zero: stops control, plays the death
    /// animation and reports the event. Deciding what happens next belongs to the
    /// game state machine, not here.
    /// </summary>
    [DisallowMultipleComponent]
    [AddComponentMenu("Wild Wild West/Player/Player Death Handler")]
    public sealed class PlayerDeathHandler : MonoBehaviour
    {
        [SerializeField] private HealthComponent health;
        [SerializeField] private Behaviour[] disableOnDeath = Array.Empty<Behaviour>();

        private IAnimationDriver animationDriver = NullAnimationDriver.Instance;

        public event Action Died;

        public void Construct(IAnimationDriver animationDriver) =>
            this.animationDriver = animationDriver ?? NullAnimationDriver.Instance;

        private void Awake()
        {
            if (health != null) health.Health.Died += OnDied;
        }

        private void OnDestroy()
        {
            if (health != null) health.Health.Died -= OnDied;
        }

        private void OnDied()
        {
            foreach (Behaviour behaviour in disableOnDeath)
            {
                if (behaviour != null) behaviour.enabled = false;
            }

            animationDriver.PlayDeath();
            Died?.Invoke();
        }
    }
}
