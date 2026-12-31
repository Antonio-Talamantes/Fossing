using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Parses finite invariant floating-point values without grouping; failures return false and zero.</summary>
    public static class TryParseInvariantDouble
    {
        /// <summary>Parses finite invariant floating-point values without grouping; failures return false and zero.</summary>
        public static bool TryParse(string value, out double result)
        {
            if (double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out result) && !double.IsNaN(result) && !double.IsInfinity(result)) return true;
            result = 0;
            return false;
        }
    }
}
