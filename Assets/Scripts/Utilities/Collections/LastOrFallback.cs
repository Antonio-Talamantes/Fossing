using System;
using System.Collections.Generic;

namespace Fossing.Utilities
{
    public static class LastOrFallback
    {
        /// <summary>
        /// Returns the last sequence element or an explicit fallback when empty.
        /// </summary>
        public static T Get<T>(IEnumerable<T> source, T fallback)
        {
            if (source == null) throw new ArgumentNullException("source");
            T result = fallback;
            foreach (T value in source)
            {
                result = value;
            }
            return result;
        }
    }
}
