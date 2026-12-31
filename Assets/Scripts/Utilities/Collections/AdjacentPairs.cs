using System;
using System.Collections.Generic;

namespace Fossing.Utilities
{
    public static class AdjacentPairs
    {
        /// <summary>
        /// Eagerly returns neighboring sequence elements as key-value pairs in one pass.
        /// </summary>
        public static List<KeyValuePair<T, T>> Create<T>(IEnumerable<T> source)
        {
            if (source == null) throw new ArgumentNullException("source");
            List<KeyValuePair<T, T>> result = new List<KeyValuePair<T, T>>();
            using (IEnumerator<T> iterator = source.GetEnumerator())
            {
                if (!iterator.MoveNext()) return result;
                T previous = iterator.Current;
                while (iterator.MoveNext())
                {
                    T current = iterator.Current;
                    result.Add(new KeyValuePair<T, T>(previous, current));
                    previous = current;
                }
            }
            return result;
        }
    }
}
