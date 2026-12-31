using System;

namespace Fossing.Utilities
{
    public static class ContainsIgnoreCase
    {
        /// <summary>
        /// Checks for an ordinal case-insensitive substring.
        /// </summary>
        public static bool Check(string value, string search)
        {
            if (value == null) throw new ArgumentNullException("value");
            if (search == null) throw new ArgumentNullException("search");
            return value.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }
}
