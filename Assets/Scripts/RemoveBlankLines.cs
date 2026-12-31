using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Removes whitespace-only lines, preserves other line content, and joins retained lines with LF; rejects null.</summary>
    public static class RemoveBlankLines
    {
        /// <summary>Removes whitespace-only lines, preserves other line content, and joins retained lines with LF; rejects null.</summary>
        public static string Remove(string value)
        {
            if (value == null) throw new ArgumentNullException("value");
            string[] lines = value.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
            List<string> retained = new List<string>();
            foreach (string line in lines) if (!string.IsNullOrWhiteSpace(line)) retained.Add(line);
            return string.Join("\n", retained.ToArray());
        }
    }
}
