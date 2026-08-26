using System;
using UnityEngine;
using WildWildWest.Core.Pooling;

namespace WildWildWest.Infrastructure.Pooling
{
    /// <summary>
    /// Adapts <see cref="ObjectPool{T}"/> to Unity: instances are created from a
    /// prefab and hidden by deactivating them instead of being destroyed.
    /// </summary>
    public sealed class MonoBehaviourPool<T> : IObjectPool<T> where T : MonoBehaviour
    {
        private readonly T prefab;
        private readonly Transform parent;
        private readonly ObjectPool<T> pool;

        public MonoBehaviourPool(T prefab, Transform parent, int prewarm = 0)
        {
            this.prefab = prefab != null ? prefab : throw new ArgumentNullException(nameof(prefab));
            this.parent = parent;

            pool = new ObjectPool<T>(Create, Activate, Deactivate, prewarm);
        }

        public int CountInactive => pool.CountInactive;

        public int CountActive => pool.CountActive;

        public T Get() => pool.Get();

        public void Release(T item) => pool.Release(item);

        public void Clear() => pool.Clear();

        private T Create()
        {
            T instance = UnityEngine.Object.Instantiate(prefab, parent);
            instance.name = prefab.name;

            return instance;
        }

        private static void Activate(T item) => item.gameObject.SetActive(true);

        private static void Deactivate(T item)
        {
            if (item == null) return;

            item.gameObject.SetActive(false);
        }
    }
}
