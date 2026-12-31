using System;

namespace Fossing.Utilities
{
    public static class IndentLines
    {
        /// <summary>
        /// Prefixes every line, including empty lines, and normalizes line endings to LF.
        /// </summary>
        public static string Indent(string value, string prefix)
        {
            if (value == null) throw new ArgumentNullException("value");
            if (prefix == null) throw new ArgumentNullException("prefix");
            string normalized = NormalizeLineEndings.ToLineFeed(value);
            return prefix + normalized.Replace("\n", "\n" + prefix);
        }
    }
}
