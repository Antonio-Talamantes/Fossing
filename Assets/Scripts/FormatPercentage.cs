using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Formats a finite fraction as an invariant percentage with zero through six decimals and no space before the percent sign.</summary>
    public static class FormatPercentage
    {
        /// <summary>Formats a finite fraction as an invariant percentage with zero through six decimals and no space before the percent sign.</summary>
        public static string Format(double fraction, int decimals)
        {
            if (double.IsNaN(fraction) || double.IsInfinity(fraction)) throw new ArgumentOutOfRangeException("fraction");
            if (decimals < 0 || decimals > 6) throw new ArgumentOutOfRangeException("decimals");
            double percentage = fraction * 100;
            if (double.IsInfinity(percentage)) throw new OverflowException();
            return percentage.ToString("F" + decimals.ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture) + "%";
        }
    }
}
