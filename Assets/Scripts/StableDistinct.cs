using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Returns first occurrences in input order using default equality, including a single null element.</summary>
    public static class StableDistinct
    {
        /// <summary>Returns first occurrences in input order using default equality, including a single null element.</summary>
        public static List<T> Create<T>(IEnumerable<T> source)
        {
            if (source == null) throw new ArgumentNullException("source");
            HashSet<T> seen = new HashSet<T>();
            List<T> result = new List<T>();
            foreach (T value in source) if (seen.Add(value)) result.Add(value);
            return result;
        }
    }
}
