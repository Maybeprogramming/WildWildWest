using NUnit.Framework;
using WildWildWest.Core.Effects;

namespace WildWildWest.Tests.EditMode.Effects
{
    [TestFixture]
    public sealed class FogRadiiTests
    {
        private const float Tolerance = 1e-4f;

        [Test]
        public void Middle_IsStartPlusFirstOffset()
        {
            var radii = new FogRadii(start: 10f, firstOffset: 4f, secondOffset: 6f);

            Assert.That(radii.Middle, Is.EqualTo(14f).Within(Tolerance));
        }

        [Test]
        public void Outer_IsSumOfStartAndBothOffsets()
        {
            var radii = new FogRadii(start: 10f, firstOffset: 4f, secondOffset: 6f);

            Assert.That(radii.Outer, Is.EqualTo(20f).Within(Tolerance));
        }

        [Test]
        public void NegativeInputs_AreClampedToZero()
        {
            var radii = new FogRadii(start: -5f, firstOffset: -1f, secondOffset: -2f);

            Assert.That(radii.Start, Is.EqualTo(0f).Within(Tolerance));
            Assert.That(radii.FirstOffset, Is.EqualTo(0f).Within(Tolerance));
            Assert.That(radii.SecondOffset, Is.EqualTo(0f).Within(Tolerance));
        }

        [Test]
        public void OuterDiameter_StaysPositive_WhenAllRadiiAreZero()
        {
            var radii = new FogRadii(start: 0f, firstOffset: 0f, secondOffset: 0f);

            Assert.That(radii.OuterDiameter, Is.GreaterThan(0f));
        }

        [Test]
        public void IsHidden_IsFalse_InsideTheOuterRadius()
        {
            var radii = new FogRadii(start: 10f, firstOffset: 5f, secondOffset: 5f);

            Assert.That(radii.IsHidden(19.9f), Is.False);
        }

        [Test]
        public void IsHidden_IsTrue_AtAndBeyondTheOuterRadius()
        {
            var radii = new FogRadii(start: 10f, firstOffset: 5f, secondOffset: 5f);

            Assert.That(radii.IsHidden(20f), Is.True);
            Assert.That(radii.IsHidden(35f), Is.True);
        }
    }
}
