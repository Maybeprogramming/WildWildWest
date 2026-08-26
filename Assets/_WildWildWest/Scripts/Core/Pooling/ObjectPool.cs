using System;
using System.Collections.Generic;

namespace WildWildWest.Core.Pooling
{
    /// <summary>
    /// Stack-based pool with pluggable creation and activation callbacks. Engine-free
    /// on purpose: the Unity-specific behaviour lives in the callbacks, so the reuse
    /// logic itself is covered by unit tests.
    /// </summary>
    public sealed class ObjectPool<T> : IObjectPool<T> where T : class
    {
        private readonly Func<T> factory;
        private readonly Action<T> onGet;
        private readonly Action<T> onRelease;
        private readonly Stack<T> inactive;

        public ObjectPool(Func<T> factory, Action<T> onGet = null, Action<T> onRelease = null, int prewarm = 0)
        {
            this.factory = factory ?? throw new ArgumentNullException(nameof(factory));
            this.onGet = onGet;
            this.onRelease = onRelease;

            inactive = new Stack<T>(Math.Max(0, prewarm));

            for (int i = 0; i < prewarm; i++) Release(this.factory());
        }

        public int CountInactive => inactive.Count;

        /// <summary>Number of instances handed out and not yet released.</summary>
        public int CountActive { get; private set; }

        public T Get()
        {
            T item = inactive.Count > 0 ? inactive.Pop() : factory();

            CountActive++;
            onGet?.Invoke(item);

            return item;
        }

        public void Release(T item)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));
            if (inactive.Contains(item)) throw new InvalidOperationException("Item has already been released.");

            if (CountActive > 0) CountActive--;

            onRelease?.Invoke(item);
            inactive.Push(item);
        }

        public void Clear()
        {
            inactive.Clear();
            CountActive = 0;
        }
    }
}
