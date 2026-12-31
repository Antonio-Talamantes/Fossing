using System;

namespace Fossing.Utilities
{
    public static class NormalizeLineEndings
    {
        /// <summary>
        /// Replaces CRLF, CR, and LF endings with a supplied LF, CRLF, or CR ending.
        /// </summary>
        public static string Normalize(string value, string ending)
        {
            if (value == null) throw new ArgumentNullException("value");
            if (ending != "\n" && ending != "\r\n" && ending != "\r")
                throw new ArgumentException("A line ending is required.", "ending");
            string normalized = ToLineFeed(value);
            return ending == "\n" ? normalized : normalized.Replace("\n", ending);
        }

        internal static string ToLineFeed(string value)
        {
            return value.Replace("\r\n", "\n").Replace('\r', '\n');
        }
    }
}
