using System;
using System.Collections.Generic;
using NUnit.Framework;
using WildWildWest.Core.Combat;
using WildWildWest.Tests.EditMode.Doubles;

namespace WildWildWest.Tests.EditMode.Combat
{
    [TestFixture]
    public sealed class WeaponSwitcherTests
    {
        [Test]
        public void Constructor_RejectsAnEmptyLoadout()
        {
            Assert.Throws<ArgumentException>(() => _ = new WeaponSwitcher(new List<IWeapon>()));
        }

        [Test]
        public void FirstWeapon_IsEquippedImmediately()
        {
            var revolver = new FakeWeapon("Revolver");

            _ = new WeaponSwitcher(new IWeapon[] { revolver });

            Assert.That(revolver.EquipCount, Is.EqualTo(1));
        }

        [Test]
        public void SwitchNext_CyclesBackToTheStart()
        {
            var revolver = new FakeWeapon("Revolver");
            var knife = new FakeWeapon("Knife");
            var switcher = new WeaponSwitcher(new IWeapon[] { revolver, knife });

            switcher.SwitchNext();
            Assert.That(switcher.Current, Is.SameAs(knife));
            Assert.That(switcher.CurrentIndex, Is.EqualTo(1));

            switcher.SwitchNext();
            Assert.That(switcher.Current, Is.SameAs(revolver));
            Assert.That(switcher.CurrentIndex, Is.Zero);
        }

        [Test]
        public void SwitchNext_UnequipsThePreviousWeapon()
        {
            var revolver = new FakeWeapon("Revolver");
            var knife = new FakeWeapon("Knife");
            var switcher = new WeaponSwitcher(new IWeapon[] { revolver, knife });

            switcher.SwitchNext();

            Assert.That(revolver.UnequipCount, Is.EqualTo(1));
            Assert.That(knife.EquipCount, Is.EqualTo(1));
        }

        [Test]
        public void SwitchNext_RaisesCurrentChanged()
        {
            var switcher = new WeaponSwitcher(new IWeapon[]
            {
                new FakeWeapon("Revolver"),
                new FakeWeapon("Knife")
            });

            IWeapon reported = null;
            switcher.CurrentChanged += weapon => reported = weapon;

            switcher.SwitchNext();

            Assert.That(reported, Is.SameAs(switcher.Current));
        }

        [Test]
        public void SwitchNext_DoesNothing_WithASingleWeapon()
        {
            var revolver = new FakeWeapon("Revolver");
            var switcher = new WeaponSwitcher(new IWeapon[] { revolver });

            switcher.SwitchNext();

            Assert.That(switcher.CurrentIndex, Is.Zero);
            Assert.That(revolver.UnequipCount, Is.Zero);
        }

        [Test]
        public void NullEntries_AreIgnored()
        {
            var switcher = new WeaponSwitcher(new IWeapon[] { null, new FakeWeapon("Knife"), null });

            Assert.That(switcher.Count, Is.EqualTo(1));
        }
    }
}
