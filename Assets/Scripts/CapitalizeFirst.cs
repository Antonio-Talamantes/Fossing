using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Uppercases the first Unicode text element with invariant culture; null and empty inputs are preserved.</summary>
    public static class CapitalizeFirst
    {
        /// <summary>Uppercases the first Unicode text element with invariant culture; null and empty inputs are preserved.</summary>
        public static string Capitalize(string value)
        {
            if (string.IsNullOrEmpty(value)) return value;
            string first = StringInfo.GetNextTextElement(value);
            return first.ToUpperInvariant() + value.Substring(first.Length);
        }
    }
}
