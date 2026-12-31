using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Formats an integer with invariant culture and no digit grouping.</summary>
    public static class FormatInvariantInt
    {
        /// <summary>Formats an integer with invariant culture and no digit grouping.</summary>
        public static string Format(int value) { return value.ToString(CultureInfo.InvariantCulture); }
    }
}
