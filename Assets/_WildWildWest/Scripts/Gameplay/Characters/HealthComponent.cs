using UnityEngine;
using WildWildWest.Core.Combat;
using HealthModel = WildWildWest.Core.Combat.Health;

namespace WildWildWest.Gameplay.Characters
{
    /// <summary>
    /// Scene-facing adapter around the domain <see cref="HealthModel"/>. Weapons hit
    /// this component through <see cref="IDamageable"/> and never learn whether the
    /// target is the player, an enemy or the boss.
    /// </summary>
    [DisallowMultipleComponent]
    [AddComponentMenu("Wild Wild West/Characters/Health")]
    public sealed class HealthComponent : MonoBehaviour, IDamageable
    {
        [SerializeField, Min(1f)] private float maxHealth = 100f;

        private HealthModel model;

        public IHealth Health => Model;

        public bool IsAlive => Model.IsAlive;

        public void TakeDamage(float amount) => Model.TakeDamage(amount);

        public void Heal(float amount) => Model.Heal(amount);

        /// <summary>Refills the pool, optionally with a new capacity. Used by the enemy pool.</summary>
        public void Restore(float newMaxHealth)
        {
            maxHealth = Mathf.Max(1f, newMaxHealth);
            Model.Restore(maxHealth);
        }

        private HealthModel Model => model ??= new HealthModel(maxHealth);

        private void Awake()
        {
            // Force creation so subscribers wiring up in Awake see a live instance.
            _ = Model;
        }
    }
}
