using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Trims and collapses consecutive Unicode whitespace to single ASCII spaces; rejects null.</summary>
    public static class CollapseWhitespace
    {
        /// <summary>Trims and collapses consecutive Unicode whitespace to single ASCII spaces; rejects null.</summary>
        public static string Collapse(string value)
        {
            if (value == null) throw new ArgumentNullException("value");
            StringBuilder result = new StringBuilder();
            bool pendingSpace = false;
            foreach (char character in value)
            {
                if (char.IsWhiteSpace(character)) { pendingSpace = result.Length > 0; continue; }
                if (pendingSpace) result.Append(' ');
                result.Append(character);
                pendingSpace = false;
            }
            return result.ToString();
        }
    }
}
