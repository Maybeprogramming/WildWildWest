using System;
using NUnit.Framework;
using WildWildWest.Core.Combat;

namespace WildWildWest.Tests.EditMode.Combat
{
    [TestFixture]
    public sealed class HealthTests
    {
        private const float Tolerance = 1e-4f;

        [Test]
        public void NewHealth_StartsFull()
        {
            var health = new Health(80f);

            Assert.That(health.Current, Is.EqualTo(80f).Within(Tolerance));
            Assert.That(health.Normalized, Is.EqualTo(1f).Within(Tolerance));
            Assert.That(health.IsAlive, Is.True);
        }

        [Test]
        public void Constructor_RejectsNonPositiveMax()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => _ = new Health(0f));
        }

        [Test]
        public void TakeDamage_ReducesCurrent()
        {
            var health = new Health(100f);

            health.TakeDamage(30f);

            Assert.That(health.Current, Is.EqualTo(70f).Within(Tolerance));
        }

        [Test]
        public void TakeDamage_ClampsAtZero()
        {
            var health = new Health(50f);

            health.TakeDamage(999f);

            Assert.That(health.Current, Is.EqualTo(0f).Within(Tolerance));
            Assert.That(health.IsAlive, Is.False);
        }

        [Test]
        public void TakeDamage_IgnoresNonPositiveAmounts()
        {
            var health = new Health(50f);
            var raised = 0;
            health.Changed += (_, _) => raised++;

            health.TakeDamage(0f);
            health.TakeDamage(-10f);

            Assert.That(health.Current, Is.EqualTo(50f).Within(Tolerance));
            Assert.That(raised, Is.Zero);
        }

        [Test]
        public void Died_IsRaisedExactlyOnce()
        {
            var health = new Health(20f);
            var deaths = 0;
            health.Died += () => deaths++;

            health.TakeDamage(20f);
            health.TakeDamage(20f);

            Assert.That(deaths, Is.EqualTo(1));
        }

        [Test]
        public void Heal_DoesNotExceedMax()
        {
            var health = new Health(100f);
            health.TakeDamage(10f);

            health.Heal(999f);

            Assert.That(health.Current, Is.EqualTo(100f).Within(Tolerance));
        }

        [Test]
        public void Heal_DoesNotReviveTheDead()
        {
            var health = new Health(10f);
            health.TakeDamage(10f);

            health.Heal(10f);

            Assert.That(health.IsAlive, Is.False);
        }

        [Test]
        public void Restore_RefillsAndChangesCapacity()
        {
            var health = new Health(10f);
            health.TakeDamage(10f);

            health.Restore(250f);

            Assert.That(health.Max, Is.EqualTo(250f).Within(Tolerance));
            Assert.That(health.Current, Is.EqualTo(250f).Within(Tolerance));
            Assert.That(health.IsAlive, Is.True);
        }

        [Test]
        public void Changed_ReportsCurrentAndMax()
        {
            var health = new Health(100f);
            float reportedCurrent = -1f;
            float reportedMax = -1f;
            health.Changed += (current, max) =>
            {
                reportedCurrent = current;
                reportedMax = max;
            };

            health.TakeDamage(25f);

            Assert.That(reportedCurrent, Is.EqualTo(75f).Within(Tolerance));
            Assert.That(reportedMax, Is.EqualTo(100f).Within(Tolerance));
        }
    }
}
