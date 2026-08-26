using System;
using UnityEngine;
using UnityEngine.AI;
using WildWildWest.Core.Combat;
using WildWildWest.Core.Enemies;
using WildWildWest.Core.Time;
using WildWildWest.Gameplay.Characters;
using WildWildWest.UI.Hud;

namespace WildWildWest.Gameplay.Enemies
{
    /// <summary>
    /// Composition root of the enemy prefab. One prefab serves every enemy kind:
    /// the differences arrive as <see cref="IEnemyStats"/> at spawn time, which is
    /// what lets the pool hand the same instance back for a bandit or a boss.
    /// </summary>
    [DisallowMultipleComponent]
    [AddComponentMenu("Wild Wild West/Enemies/Enemy Composition")]
    public sealed class EnemyComposition : MonoBehaviour
    {
        /// <summary>Prefab-authored capsule dimensions that stats scale from.</summary>
        private const float BaseRadius = 0.4f;
        private const float BaseHeight = 2f;

        [Header("Character")]
        [SerializeField] private HealthComponent health;
        [SerializeField] private MecanimAnimationDriver animationDriver;
        [SerializeField] private HitReaction hitReaction;
        [SerializeField] private BodyTint bodyTint;

        [Header("Behaviour")]
        [SerializeField] private NavMeshChaser chaser;
        [SerializeField] private MeleeAttacker attacker;
        [SerializeField] private EnemyDeathHandler deathHandler;

        [Header("Scene references")]
        [SerializeField] private NavMeshAgent agent;
        [SerializeField] private CapsuleCollider hitbox;
        [SerializeField] private Transform view;
        [SerializeField] private HealthBarView healthBar;

        private bool isSubscribedToDeath;

        /// <summary>Stats of the kind this instance currently represents.</summary>
        public IEnemyStats Stats { get; private set; }

        public event Action<EnemyComposition> Died;

        public void Construct(
            IEnemyStats stats,
            ITimeProvider time,
            Transform target,
            IDamageable targetDamageable,
            Vector3 spawnPosition)
        {
            if (stats == null) throw new ArgumentNullException(nameof(stats));

            Stats = stats;

            ApplyShape(stats.BodyScale);
            bodyTint?.Apply(stats.BodyColor);

            animationDriver?.ResetState();
            deathHandler?.Revive();
            health?.Restore(stats.MaxHealth);

            chaser?.Warp(spawnPosition);
            chaser?.Construct(target, animationDriver, stats.MoveSpeed, stats.AttackRange * 0.8f);
            attacker?.Construct(
                time,
                target,
                targetDamageable,
                animationDriver,
                stats.AttackDamage,
                stats.AttackInterval,
                stats.AttackRange);

            hitReaction?.Construct(animationDriver);
            SubscribeToDeath();

            if (healthBar == null) return;

            healthBar.SetLocalHeight(BaseHeight * stats.BodyScale + 0.55f);
            healthBar.ApplyStyle(stats.HealthBar);
            healthBar.Construct(health != null ? health.Health : null);
            healthBar.SetVisible(true);
        }

        private void ApplyShape(float scale)
        {
            if (view != null) view.localScale = Vector3.one * scale;

            if (hitbox != null)
            {
                hitbox.radius = BaseRadius * scale;
                hitbox.height = BaseHeight * scale;
                hitbox.center = new Vector3(0f, BaseHeight * 0.5f * scale, 0f);
            }

            if (agent == null) return;

            agent.radius = BaseRadius * scale;
            agent.height = BaseHeight * scale;
        }

        private void SubscribeToDeath()
        {
            if (isSubscribedToDeath || deathHandler == null) return;

            deathHandler.Construct(animationDriver);
            deathHandler.Died += OnDeathHandled;
            isSubscribedToDeath = true;
        }

        private void OnDeathHandled(EnemyDeathHandler _)
        {
            healthBar?.SetVisible(false);
            Died?.Invoke(this);
        }

        private void OnDestroy()
        {
            if (isSubscribedToDeath && deathHandler != null) deathHandler.Died -= OnDeathHandled;
        }
    }
}
