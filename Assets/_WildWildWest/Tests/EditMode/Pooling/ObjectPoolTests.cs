using System.Collections.Generic;
using NUnit.Framework;
using WildWildWest.Core.Pooling;

namespace WildWildWest.Tests.EditMode.Pooling
{
    [TestFixture]
    public sealed class ObjectPoolTests
    {
        private sealed class Item
        {
            public int Id { get; set; }
        }

        [Test]
        public void Get_WhenPoolIsEmpty_CreatesNewInstance()
        {
            int created = 0;
            var pool = new ObjectPool<Item>(() => new Item { Id = ++created });

            pool.Get();
            pool.Get();

            Assert.That(created, Is.EqualTo(2));
        }

        [Test]
        public void Get_AfterRelease_ReusesTheSameInstance()
        {
            var pool = new ObjectPool<Item>(() => new Item());

            Item first = pool.Get();
            pool.Release(first);

            Assert.That(pool.Get(), Is.SameAs(first));
        }

        [Test]
        public void Constructor_WithPrewarm_FillsPool()
        {
            var pool = new ObjectPool<Item>(() => new Item(), prewarm: 3);

            Assert.That(pool.CountInactive, Is.EqualTo(3));
        }

        [Test]
        public void Constructor_WithPrewarm_HandsOutNothing()
        {
            var pool = new ObjectPool<Item>(() => new Item(), prewarm: 3);

            Assert.That(pool.CountActive, Is.Zero);
        }

        [Test]
        public void Get_InvokesGetCallback()
        {
            var activated = new List<Item>();
            var pool = new ObjectPool<Item>(() => new Item(), onGet: activated.Add);

            Item item = pool.Get();

            Assert.That(activated, Is.EqualTo(new[] { item }));
        }

        [Test]
        public void Release_InvokesReleaseCallback()
        {
            var deactivated = new List<Item>();
            var pool = new ObjectPool<Item>(() => new Item(), onRelease: deactivated.Add);

            Item item = pool.Get();
            pool.Release(item);

            Assert.That(deactivated, Is.EqualTo(new[] { item }));
        }

        [Test]
        public void CountActive_TracksOutstandingInstances()
        {
            var pool = new ObjectPool<Item>(() => new Item());

            Item first = pool.Get();
            pool.Get();
            pool.Release(first);

            Assert.That(pool.CountActive, Is.EqualTo(1));
        }

        [Test]
        public void CountInactive_TracksReleasedInstances()
        {
            var pool = new ObjectPool<Item>(() => new Item());

            Item first = pool.Get();
            pool.Get();
            pool.Release(first);

            Assert.That(pool.CountInactive, Is.EqualTo(1));
        }

        [Test]
        public void Release_CalledTwiceForSameInstance_Throws()
        {
            var pool = new ObjectPool<Item>(() => new Item());
            Item item = pool.Get();
            pool.Release(item);

            Assert.That(() => pool.Release(item), Throws.InvalidOperationException);
        }

        [Test]
        public void Clear_DropsPooledInstances()
        {
            var pool = new ObjectPool<Item>(() => new Item(), prewarm: 4);

            pool.Clear();

            Assert.That(pool.CountInactive, Is.Zero);
        }
    }
}
