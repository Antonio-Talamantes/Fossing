using System;
using System.Globalization;

namespace Fossing.Utilities
{
    public static class FormatPercentage
    {
        /// <summary>
        /// Displays a fraction as a percentage with zero to six decimal places, for example 0.125 as
        /// 12.5%.
        /// </summary>
        public static string Format(double fraction, int decimals)
        {
            DoubleRange.RequireFinite(fraction, "fraction");
            if (decimals < 0 || decimals > 6)
                throw new ArgumentOutOfRangeException("decimals");
            double percentage = fraction * 100;
            if (double.IsInfinity(percentage)) throw new OverflowException();
            return percentage.ToString("F" + decimals.ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture) + "%";
        }
    }
}
