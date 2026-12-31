using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Removes one matching suffix using ordinal comparison; rejects null arguments.</summary>
    public static class RemoveSuffix
    {
        /// <summary>Removes one matching suffix using ordinal comparison; rejects null arguments.</summary>
        public static string Apply(string value, string suffix)
        {
            if (value == null) throw new ArgumentNullException("value");
            if (suffix == null) throw new ArgumentNullException("suffix");
            return value.EndsWith(suffix, StringComparison.Ordinal) ? value.Substring(0, value.Length - suffix.Length) : value;
        }
    }
}
