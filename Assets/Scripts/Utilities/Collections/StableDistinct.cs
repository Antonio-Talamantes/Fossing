using System;
using System.Collections.Generic;

namespace Fossing.Utilities
{
    public static class StableDistinct
    {
        /// <summary>
        /// Keeps the first occurrence of each value in input order, using default equality.
        /// </summary>
        public static List<T> Create<T>(IEnumerable<T> source)
        {
            if (source == null) throw new ArgumentNullException("source");
            HashSet<T> seen = new HashSet<T>();
            List<T> result = new List<T>();
            foreach (T value in source)
            {
                if (seen.Add(value)) result.Add(value);
            }
            return result;
        }
    }
}
