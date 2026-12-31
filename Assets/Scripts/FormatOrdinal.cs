using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Formats signed integers with English ordinal suffixes, including the 11th through 13th exceptions.</summary>
    public static class FormatOrdinal
    {
        /// <summary>Formats signed integers with English ordinal suffixes, including the 11th through 13th exceptions.</summary>
        public static string Format(int value)
        {
            long magnitude = Math.Abs((long)value);
            long lastTwo = magnitude % 100;
            string suffix = "th";
            if (lastTwo < 11 || lastTwo > 13)
            {
                switch (magnitude % 10) { case 1: suffix = "st"; break; case 2: suffix = "nd"; break; case 3: suffix = "rd"; break; }
            }
            return value.ToString(CultureInfo.InvariantCulture) + suffix;
        }
    }
}
