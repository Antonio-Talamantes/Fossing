using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Counts nonoverlapping ordinal substring matches; rejects null arguments and an empty search string.</summary>
    public static class CountOccurrences
    {
        /// <summary>Counts nonoverlapping ordinal substring matches; rejects null arguments and an empty search string.</summary>
        public static int Count(string value, string search)
        {
            if (value == null) throw new ArgumentNullException("value");
            if (search == null) throw new ArgumentNullException("search");
            if (search.Length == 0) throw new ArgumentException("Search must not be empty.", "search");
            int count = 0, position = 0;
            while ((position = value.IndexOf(search, position, StringComparison.Ordinal)) >= 0)
            { count++; position += search.Length; }
            return count;
        }
    }
}
