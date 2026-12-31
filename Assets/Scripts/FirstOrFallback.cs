using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Returns the first sequence element or an explicit fallback when empty; rejects null.</summary>
    public static class FirstOrFallback
    {
        /// <summary>Returns the first sequence element or an explicit fallback when empty; rejects null.</summary>
        public static T Get<T>(IEnumerable<T> source, T fallback)
        {
            if (source == null) throw new ArgumentNullException("source");
            foreach (T value in source) return value;
            return fallback;
        }
    }
}
