using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Formats a duration with the invariant constant format, preserving fractional ticks and its sign.</summary>
    public static class FormatTimeSpanInvariant
    {
        /// <summary>Formats a duration with the invariant constant format, preserving fractional ticks and its sign.</summary>
        public static string Format(TimeSpan value) { return value.ToString("c", CultureInfo.InvariantCulture); }
    }
}
