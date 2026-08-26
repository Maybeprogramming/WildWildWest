using UnityEngine;
using WildWildWest.Core.Combat;
using WildWildWest.Core.Enemies;

namespace WildWildWest.Gameplay.Enemies
{
    /// <summary>
    /// Data for one enemy kind. The boss is an asset of this same type with larger
    /// numbers and a health bar enabled, not a separate class.
    /// </summary>
    [CreateAssetMenu(
        fileName = "EnemyConfig",
        menuName = "Wild Wild West/Enemies/Enemy Config",
        order = 0)]
    public sealed class EnemyConfig : ScriptableObject, IEnemyStats
    {
        [Header("Identity")]
        [SerializeField] private string displayName = "Bandit";

        [Header("Combat")]
        [SerializeField, Min(1f)] private float maxHealth = 60f;
        [SerializeField, Min(0f)] private float attackDamage = 12f;
        [SerializeField, Min(0.1f)] private float attackInterval = 1.2f;
        [SerializeField, Min(0.5f)] private float attackRange = 2f;

        [Header("Movement")]
        [SerializeField, Min(0.1f)] private float moveSpeed = 3.4f;

        [Header("Presentation")]
        [SerializeField, Min(0.2f)] private float bodyScale = 1f;
        [SerializeField] private Color bodyColor = new Color(0.62f, 0.24f, 0.20f);
        [SerializeField] private HealthBarStyle healthBar = new HealthBarStyle();

        public string DisplayName => string.IsNullOrWhiteSpace(displayName) ? name : displayName;

        public float MaxHealth => maxHealth;

        public float MoveSpeed => moveSpeed;

        public float AttackDamage => attackDamage;

        public float AttackInterval => attackInterval;

        public float AttackRange => attackRange;

        public float BodyScale => bodyScale;

        public Color BodyColor => bodyColor;

        public HealthBarStyle HealthBar => healthBar;
    }
}
