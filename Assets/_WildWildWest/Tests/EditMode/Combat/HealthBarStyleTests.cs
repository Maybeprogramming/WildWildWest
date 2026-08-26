using NUnit.Framework;
using UnityEngine;
using WildWildWest.Core.Combat;

namespace WildWildWest.Tests.EditMode.Combat
{
    [TestFixture]
    public sealed class HealthBarStyleTests
    {
        [Test]
        public void FillWidth_AtFullHealth_EqualsBarWidth()
        {
            HealthBarStyle style = HealthBarStyle.Boss();

            Assert.That(style.FillWidth(1f), Is.EqualTo(style.Size.x));
        }

        [Test]
        public void FillWidth_AtHalfHealth_IsHalfWidth()
        {
            HealthBarStyle style = HealthBarStyle.RegularEnemy();

            Assert.That(style.FillWidth(0.5f), Is.EqualTo(style.Size.x * 0.5f).Within(0.001f));
        }

        [Test]
        public void FillWidth_ClampsBelowZero()
        {
            Assert.That(HealthBarStyle.Hud().FillWidth(-2f), Is.Zero);
        }

        [Test]
        public void FillWidth_ClampsAboveOne()
        {
            HealthBarStyle style = HealthBarStyle.Hud();

            Assert.That(style.FillWidth(4f), Is.EqualTo(style.Size.x));
        }

        [Test]
        public void BossBar_IsWiderThanRegularEnemyBar()
        {
            Assert.That(HealthBarStyle.Boss().Size.x, Is.GreaterThan(HealthBarStyle.RegularEnemy().Size.x));
        }
    }
}
