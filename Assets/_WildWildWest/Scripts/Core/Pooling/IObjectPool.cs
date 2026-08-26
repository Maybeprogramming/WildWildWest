namespace WildWildWest.Core.Pooling
{
    /// <summary>Reuses instances instead of allocating and destroying them per wave.</summary>
    public interface IObjectPool<T> where T : class
    {
        int CountInactive { get; }

        T Get();

        void Release(T item);

        void Clear();
    }
}
