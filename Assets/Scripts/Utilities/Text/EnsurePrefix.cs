using System;

namespace Fossing.Utilities
{
    public static class EnsurePrefix
    {
        /// <summary>
        /// Adds a missing prefix using ordinal comparison.
        /// </summary>
        public static string Apply(string value, string prefix)
        {
            if (value == null) throw new ArgumentNullException("value");
            if (prefix == null) throw new ArgumentNullException("prefix");
            return value.StartsWith(prefix, StringComparison.Ordinal) ? value : prefix + value;
        }
    }
}
