using System;

namespace Fossing.Utilities
{
    public static class RemapDouble
    {
        /// <summary>
        /// Maps a value between two ranges, clamping at either end. Reversed ranges are supported.
        /// </summary>
        public static double Map(double value, double sourceStart, double sourceEnd, double targetStart, double targetEnd)
        {
            DoubleRange.RequireFinite(value, "value");
            DoubleRange.RequireFinite(sourceStart, "sourceStart");
            DoubleRange.RequireFinite(sourceEnd, "sourceEnd");
            DoubleRange.RequireFinite(targetStart, "targetStart");
            DoubleRange.RequireFinite(targetEnd, "targetEnd");
            if (sourceStart == sourceEnd)
                throw new ArgumentException("Source endpoints must differ.");

            double amount = DoubleRange.Fraction(sourceStart, sourceEnd, value);
            return DoubleRange.Interpolate(targetStart, targetEnd, amount);
        }
    }
}
