using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Adds a missing suffix using ordinal comparison; rejects null arguments.</summary>
    public static class EnsureSuffix
    {
        /// <summary>Adds a missing suffix using ordinal comparison; rejects null arguments.</summary>
        public static string Apply(string value, string suffix)
        {
            if (value == null) throw new ArgumentNullException("value");
            if (suffix == null) throw new ArgumentNullException("suffix");
            return value.EndsWith(suffix, StringComparison.Ordinal) ? value : value + suffix;
        }
    }
}
