using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Returns the last sequence element or an explicit fallback when empty; rejects null.</summary>
    public static class LastOrFallback
    {
        /// <summary>Returns the last sequence element or an explicit fallback when empty; rejects null.</summary>
        public static T Get<T>(IEnumerable<T> source, T fallback)
        {
            if (source == null) throw new ArgumentNullException("source");
            T result = fallback;
            foreach (T value in source) result = value;
            return result;
        }
    }
}
