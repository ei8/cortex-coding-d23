using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

namespace ei8.Cortex.Coding.d23.Process
{
    public class ConcurrentListChunk<T> : IConcurrentListChunk<T>
        where T : IChunk
    {
        private readonly ConcurrentDictionary<int, T> innerDictionary;
        private readonly object lockObject = new();

        public ConcurrentListChunk(IEnumerable<T> items)
        {
            this.innerDictionary = new ConcurrentDictionary<int, T>();
            foreach (var item in items)
                this.Add(item);
        }

        public ConcurrentListChunk() : this([]) { }

        public IEnumerable<T> Items => this.innerDictionary.Values;

        public int Count => this.innerDictionary.Count;

        public void Add(T item)
        {
            lock (this.lockObject)
                if (!this.innerDictionary.TryAdd(this.innerDictionary.Count, item))
                    throw new InvalidOperationException("Item already exists.");
        }

        public void Clear()
        {
            this.innerDictionary.Clear();
        }

        public T ItemAt(int index)
        {
            if (this.innerDictionary.TryGetValue(index, out var result))
                return result;
            else
                throw new IndexOutOfRangeException();
        }
    }
}