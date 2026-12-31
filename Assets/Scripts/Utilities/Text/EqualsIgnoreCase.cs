using System;

namespace Fossing.Utilities
{
    public static class EqualsIgnoreCase
    {
        /// <summary>
        /// Compares strings with ordinal case-insensitive rules, treating two nulls as equal.
        /// </summary>
        public static bool Compare(string first, string second)
        {
            return string.Equals(first, second, StringComparison.OrdinalIgnoreCase);
        }
    }
}
