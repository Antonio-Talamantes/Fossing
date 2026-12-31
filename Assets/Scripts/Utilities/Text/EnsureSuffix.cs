using System;

namespace Fossing.Utilities
{
    public static class EnsureSuffix
    {
        /// <summary>
        /// Adds a missing suffix using ordinal comparison.
        /// </summary>
        public static string Apply(string value, string suffix)
        {
            if (value == null) throw new ArgumentNullException("value");
            if (suffix == null) throw new ArgumentNullException("suffix");
            return value.EndsWith(suffix, StringComparison.Ordinal) ? value : value + suffix;
        }
    }
}
