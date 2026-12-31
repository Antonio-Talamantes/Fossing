using System;

namespace Fossing.Utilities
{
    public static class SplitLines
    {
        /// <summary>
        /// Splits CRLF, CR, and LF line endings while preserving empty and trailing lines.
        /// </summary>
        public static string[] Split(string value)
        {
            if (value == null) throw new ArgumentNullException("value");
            return NormalizeLineEndings.ToLineFeed(value).Split('\n');
        }
    }
}
