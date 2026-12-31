using System;

namespace Fossing.Utilities
{
    public static class ClampDouble
    {
        /// <summary>
        /// Clamps finite numbers to inclusive finite bounds; rejects reversed bounds and nonfinite
        /// inputs.
        /// </summary>
        public static double Clamp(double value, double minimum, double maximum)
        {
            DoubleRange.RequireFinite(value, "value");
            DoubleRange.RequireFinite(minimum, "minimum");
            DoubleRange.RequireFinite(maximum, "maximum");
            if (minimum > maximum) throw new ArgumentException("Minimum exceeds maximum.");
            return value < minimum ? minimum : (value > maximum ? maximum : value);
        }
    }
}
