using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Prefixes every line, including empty lines, and normalizes line endings to LF; rejects null arguments.</summary>
    public static class IndentLines
    {
        /// <summary>Prefixes every line, including empty lines, and normalizes line endings to LF; rejects null arguments.</summary>
        public static string Indent(string value, string prefix)
        {
            if (value == null) throw new ArgumentNullException("value");
            if (prefix == null) throw new ArgumentNullException("prefix");
            string normalized = value.Replace("\r\n", "\n").Replace('\r', '\n');
            return prefix + normalized.Replace("\n", "\n" + prefix);
        }
    }
}
