using System;

namespace Fossing.Utilities
{
    public static class RemovePrefix
    {
        /// <summary>
        /// Removes one matching prefix using ordinal comparison.
        /// </summary>
        public static string Apply(string value, string prefix)
        {
            if (value == null) throw new ArgumentNullException("value");
            if (prefix == null) throw new ArgumentNullException("prefix");
            return value.StartsWith(prefix, StringComparison.Ordinal) ? value.Substring(prefix.Length) : value;
        }
    }
}
