using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Keeps at most the requested number of Unicode text elements; rejects null and negative limits.</summary>
    public static class TruncateText
    {
        /// <summary>Keeps at most the requested number of Unicode text elements; rejects null and negative limits.</summary>
        public static string Truncate(string value, int maximumElements)
        {
            if (value == null) throw new ArgumentNullException("value");
            if (maximumElements < 0) throw new ArgumentOutOfRangeException("maximumElements");
            int[] starts = StringInfo.ParseCombiningCharacters(value);
            return starts.Length <= maximumElements ? value : value.Substring(0, starts[maximumElements]);
        }
    }
}
