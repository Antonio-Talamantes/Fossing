using System;
using System.Globalization;

namespace Fossing.Utilities
{
    public static class FormatOrdinal
    {
        /// <summary>
        /// Appends an English ordinal suffix, including forms such as 11th, 112th and 123rd.
        /// </summary>
        public static string Format(int value)
        {
            long magnitude = Math.Abs((long)value);
            long lastTwo = magnitude % 100;
            string suffix = "th";
            if (lastTwo < 11 || lastTwo > 13)
            {
                switch (magnitude % 10)
                {
                    case 1: suffix = "st"; break;
                    case 2: suffix = "nd"; break;
                    case 3: suffix = "rd"; break;
                }
            }
            return value.ToString(CultureInfo.InvariantCulture) + suffix;
        }
    }
}
