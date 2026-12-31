using System;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    public static class ReverseText
    {
        /// <summary>
        /// Reverses Unicode text elements rather than UTF-16 code units.
        /// </summary>
        public static string Reverse(string value)
        {
            if (value == null) throw new ArgumentNullException("value");
            int[] starts = StringInfo.ParseCombiningCharacters(value);
            StringBuilder result = new StringBuilder(value.Length);
            for (int i = starts.Length - 1; i >= 0; i--)
            {
                int end = i + 1 < starts.Length ? starts[i + 1] : value.Length;
                result.Append(value, starts[i], end - starts[i]);
            }
            return result.ToString();
        }
    }
}
