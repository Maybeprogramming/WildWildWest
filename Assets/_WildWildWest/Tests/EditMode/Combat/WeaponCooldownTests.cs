using NUnit.Framework;
using WildWildWest.Core.Combat;
using WildWildWest.Tests.EditMode.Doubles;

namespace WildWildWest.Tests.EditMode.Combat
{
    [TestFixture]
    public sealed class WeaponCooldownTests
    {
        [Test]
        public void IsReady_BeforeFirstUse()
        {
            var cooldown = new WeaponCooldown(new FakeTimeProvider(), 0.5f);

            Assert.That(cooldown.IsReady, Is.True);
        }

        [Test]
        public void SecondConsume_IsBlockedWithinTheInterval()
        {
            var time = new FakeTimeProvider();
            var cooldown = new WeaponCooldown(time, 0.5f);

            Assert.That(cooldown.TryConsume(), Is.True);

            time.Advance(0.4f);

            Assert.That(cooldown.TryConsume(), Is.False);
        }

        [Test]
        public void ConsumeSucceeds_OnceTheIntervalHasPassed()
        {
            var time = new FakeTimeProvider();
            var cooldown = new WeaponCooldown(time, 0.5f);
            cooldown.TryConsume();

            time.Advance(0.5f);

            Assert.That(cooldown.TryConsume(), Is.True);
        }

        [Test]
        public void NegativeInterval_IsTreatedAsZero()
        {
            var cooldown = new WeaponCooldown(new FakeTimeProvider(), -3f);

            Assert.That(cooldown.Interval, Is.EqualTo(0f));
            Assert.That(cooldown.TryConsume(), Is.True);
            Assert.That(cooldown.TryConsume(), Is.True);
        }

        [Test]
        public void Reset_MakesTheWeaponImmediatelyReady()
        {
            var time = new FakeTimeProvider();
            var cooldown = new WeaponCooldown(time, 10f);
            cooldown.TryConsume();

            cooldown.Reset();

            Assert.That(cooldown.TryConsume(), Is.True);
        }
    }
}
