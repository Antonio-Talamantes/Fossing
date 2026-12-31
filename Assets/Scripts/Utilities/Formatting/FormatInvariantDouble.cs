using System.Globalization;

namespace Fossing.Utilities
{
    public static class FormatInvariantDouble
    {
        /// <summary>
        /// Formats a finite double using the invariant round-trip representation; rejects nonfinite
        /// inputs.
        /// </summary>
        public static string Format(double value)
        {
            DoubleRange.RequireFinite(value, "value");
            return value.ToString("R", CultureInfo.InvariantCulture);
        }
    }
}
