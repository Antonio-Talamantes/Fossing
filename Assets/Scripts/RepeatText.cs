using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Repeats a string a nonnegative number of times with checked output length; rejects null.</summary>
    public static class RepeatText
    {
        /// <summary>Repeats a string a nonnegative number of times with checked output length; rejects null.</summary>
        public static string Repeat(string value, int count)
        {
            if (value == null) throw new ArgumentNullException("value");
            if (count < 0) throw new ArgumentOutOfRangeException("count");
            if (value.Length == 0 || count == 0) return string.Empty;
            StringBuilder result = new StringBuilder(checked(value.Length * count));
            for (int i = 0; i < count; i++) result.Append(value);
            return result.ToString();
        }
    }
}
