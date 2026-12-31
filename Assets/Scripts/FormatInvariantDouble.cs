using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Formats a finite double using the invariant round-trip representation; rejects nonfinite inputs.</summary>
    public static class FormatInvariantDouble
    {
        /// <summary>Formats a finite double using the invariant round-trip representation; rejects nonfinite inputs.</summary>
        public static string Format(double value)
        {
            if (double.IsNaN(value) || double.IsInfinity(value)) throw new ArgumentOutOfRangeException("value");
            return value.ToString("R", CultureInfo.InvariantCulture);
        }
    }
}
