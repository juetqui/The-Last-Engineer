using System.Collections.Generic;

namespace DialogueSystem
{
    /// <summary>
    /// Cola acotada ordenada por prioridad descendente; entre prioridades iguales respeta el orden
    /// de llegada (FIFO). Pensada para pocas entradas (diálogos pendientes): inserción O(n), sin
    /// asignaciones después de construirla.
    /// </summary>
    public sealed class PriorityFifoQueue<T> where T : class
    {
        private readonly List<T> _items;
        private readonly List<int> _priorities;

        public int Capacity { get; }
        public int Count => _items.Count;
        public bool HasRoom => _items.Count < Capacity;

        public PriorityFifoQueue(int capacity)
        {
            Capacity = capacity < 1 ? 1 : capacity;
            _items = new List<T>(Capacity);
            _priorities = new List<int>(Capacity);
        }

        /// <summary>Inserta el elemento. Devuelve false si es null, ya está en la cola o no hay lugar.</summary>
        public bool TryEnqueue(T item, int priority)
        {
            if (item == null || !HasRoom || Contains(item)) return false;

            int index = _items.Count;
            for (int i = 0; i < _priorities.Count; i++)
            {
                if (priority > _priorities[i])
                {
                    index = i;
                    break;
                }
            }

            _items.Insert(index, item);
            _priorities.Insert(index, priority);
            return true;
        }

        /// <summary>Saca el elemento de mayor prioridad (el más antiguo entre iguales).</summary>
        public bool TryDequeue(out T item)
        {
            if (_items.Count == 0)
            {
                item = null;
                return false;
            }

            item = _items[0];
            _items.RemoveAt(0);
            _priorities.RemoveAt(0);
            return true;
        }

        public bool Remove(T item)
        {
            int index = _items.IndexOf(item);
            if (index < 0) return false;

            _items.RemoveAt(index);
            _priorities.RemoveAt(index);
            return true;
        }

        public bool Contains(T item) => _items.IndexOf(item) >= 0;

        public T PeekAt(int index) => _items[index];
    }
}
