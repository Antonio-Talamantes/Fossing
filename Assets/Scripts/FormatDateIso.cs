using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Formats the calendar date as invariant yyyy-MM-dd without timezone conversion.</summary>
    public static class FormatDateIso
    {
        /// <summary>Formats the calendar date as invariant yyyy-MM-dd without timezone conversion.</summary>
        public static string Format(DateTime value) { return value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture); }
    }
}
