using System;
using System.Collections.Generic;

namespace Fossing.Utilities
{
    public static class BatchItems
    {
        /// <summary>
        /// Splits a sequence into arrays of at most batchSize elements and keeps any partial final
        /// batch.
        /// </summary>
        public static List<T[]> Create<T>(IEnumerable<T> source, int batchSize)
        {
            if (source == null) throw new ArgumentNullException("source");
            if (batchSize <= 0) throw new ArgumentOutOfRangeException("batchSize");
            List<T[]> result = new List<T[]>();
            List<T> current = new List<T>();
            foreach (T value in source)
            {
                current.Add(value);
                if (current.Count == batchSize)
                {
                    result.Add(current.ToArray());
                    current.Clear();
                }
            }
            if (current.Count > 0) result.Add(current.ToArray());
            return result;
        }
    }
}
