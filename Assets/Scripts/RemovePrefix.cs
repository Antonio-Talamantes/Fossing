using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Removes one matching prefix using ordinal comparison; rejects null arguments.</summary>
    public static class RemovePrefix
    {
        /// <summary>Removes one matching prefix using ordinal comparison; rejects null arguments.</summary>
        public static string Apply(string value, string prefix)
        {
            if (value == null) throw new ArgumentNullException("value");
            if (prefix == null) throw new ArgumentNullException("prefix");
            return value.StartsWith(prefix, StringComparison.Ordinal) ? value.Substring(prefix.Length) : value;
        }
    }
}
