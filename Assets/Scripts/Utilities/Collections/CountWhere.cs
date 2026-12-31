using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Counts matching sequence elements in one pass with checked arithmetic; rejects null arguments.</summary>
    public static class CountWhere
    {
        /// <summary>Counts matching sequence elements in one pass with checked arithmetic; rejects null arguments.</summary>
        public static int Count<T>(IEnumerable<T> source, Func<T, bool> predicate)
        {
            if (source == null) throw new ArgumentNullException("source");
            if (predicate == null) throw new ArgumentNullException("predicate");
            int count = 0;
            foreach (T value in source) if (predicate(value)) count = checked(count + 1);
            return count;
        }
    }
}
