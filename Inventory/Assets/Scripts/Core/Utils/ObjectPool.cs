namespace Inventory.Core.Utils
{
    /// <summary>
    /// Generic object pool to reduce GC allocations
    /// </summary>
    public class ObjectPool<T> where T : class
    {
        private readonly System.Collections.Generic.Stack<T> _pool;
        private readonly System.Func<T> _createFunc;
        private readonly System.Action<T> _resetAction;
        private readonly object _lock = new object();

        public ObjectPool(
            System.Func<T> createFunc,
            System.Action<T> resetAction = null,
            int initialSize = 10)
        {
            _createFunc = createFunc;
            _resetAction = resetAction;
            _pool = new System.Collections.Generic.Stack<T>(initialSize);

            for (var i = 0; i < initialSize; i++)
            {
                _pool.Push(_createFunc());
            }
        }

        public T Get()
        {
            lock (_lock)
            {
                return _pool.Count > 0 ? _pool.Pop() : _createFunc();
            }
        }

        public void Return(T obj)
        {
            _resetAction?.Invoke(obj);
            lock (_lock)
            {
                _pool.Push(obj);
            }
        }
    }
}
