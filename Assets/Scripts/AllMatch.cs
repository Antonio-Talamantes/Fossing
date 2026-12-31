using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Tests whether all sequence elements match, with short-circuit evaluation and null validation.</summary>
    public static class AllMatch
    {
        /// <summary>Tests whether all sequence elements match, with short-circuit evaluation and null validation.</summary>
        public static bool Check<T>(IEnumerable<T> source, Func<T, bool> predicate)
        {
            if (source == null) throw new ArgumentNullException("source");
            if (predicate == null) throw new ArgumentNullException("predicate");
            foreach (T value in source) if (!predicate(value)) return false;
            return true;
        }
    }
}
