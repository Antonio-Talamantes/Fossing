using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Finds the zero-based index of the first predicate match in one pass; returns minus one if absent.</summary>
    public static class FindIndex
    {
        /// <summary>Finds the zero-based index of the first predicate match in one pass; returns minus one if absent.</summary>
        public static int Find<T>(IEnumerable<T> source, Func<T, bool> predicate)
        {
            if (source == null) throw new ArgumentNullException("source");
            if (predicate == null) throw new ArgumentNullException("predicate");
            int index = 0;
            foreach (T value in source) { if (predicate(value)) return index; index = checked(index + 1); }
            return -1;
        }
    }
}
