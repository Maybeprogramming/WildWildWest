using UnityEngine;
using WildWildWest.Core.Combat;
using WildWildWest.Core.Enemies;

namespace WildWildWest.Tests.EditMode.Doubles
{
    /// <summary>Enemy stats without a ScriptableObject asset behind them.</summary>
    internal sealed class FakeEnemyStats : IEnemyStats
    {
        public FakeEnemyStats(string displayName = "Fake") => DisplayName = displayName;

        public string DisplayName { get; }

        public float MaxHealth { get; set; } = 10f;

        public float MoveSpeed { get; set; } = 1f;

        public float AttackDamage { get; set; } = 1f;

        public float AttackInterval { get; set; } = 1f;

        public float AttackRange { get; set; } = 1f;

        public float BodyScale { get; set; } = 1f;

        public Color BodyColor { get; set; } = Color.white;

        public HealthBarStyle HealthBar { get; set; } = HealthBarStyle.RegularEnemy();
    }
}
