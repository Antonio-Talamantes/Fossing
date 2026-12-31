using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Eagerly returns neighboring sequence elements as key-value pairs in one pass; rejects null.</summary>
    public static class AdjacentPairs
    {
        /// <summary>Eagerly returns neighboring sequence elements as key-value pairs in one pass; rejects null.</summary>
        public static List<KeyValuePair<T, T>> Create<T>(IEnumerable<T> source)
        {
            if (source == null) throw new ArgumentNullException("source");
            List<KeyValuePair<T, T>> result = new List<KeyValuePair<T, T>>();
            using (IEnumerator<T> iterator = source.GetEnumerator())
            {
                if (!iterator.MoveNext()) return result;
                T previous = iterator.Current;
                while (iterator.MoveNext())
                { result.Add(new KeyValuePair<T, T>(previous, iterator.Current)); previous = iterator.Current; }
            }
            return result;
        }
    }
}
