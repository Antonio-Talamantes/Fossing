using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Checks for an ordinal case-insensitive substring; rejects null arguments.</summary>
    public static class ContainsIgnoreCase
    {
        /// <summary>Checks for an ordinal case-insensitive substring; rejects null arguments.</summary>
        public static bool Check(string value, string search)
        {
            if (value == null) throw new ArgumentNullException("value");
            if (search == null) throw new ArgumentNullException("search");
            return value.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }
}
