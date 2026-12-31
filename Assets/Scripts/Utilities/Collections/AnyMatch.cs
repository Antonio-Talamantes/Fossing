using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Tests whether any sequence elements match, with short-circuit evaluation and null validation.</summary>
    public static class AnyMatch
    {
        /// <summary>Tests whether any sequence elements match, with short-circuit evaluation and null validation.</summary>
        public static bool Check<T>(IEnumerable<T> source, Func<T, bool> predicate)
        {
            if (source == null) throw new ArgumentNullException("source");
            if (predicate == null) throw new ArgumentNullException("predicate");
            foreach (T value in source) if (predicate(value)) return true;
            return false;
        }
    }
}
