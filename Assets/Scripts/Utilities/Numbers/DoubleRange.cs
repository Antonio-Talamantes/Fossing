using System;

namespace Fossing.Utilities
{
    internal static class DoubleRange
    {
        internal static void RequireFinite(double value, string parameter)
        {
            if (double.IsNaN(value) || double.IsInfinity(value))
                throw new ArgumentOutOfRangeException(parameter);
        }

        // Callers decide what an empty range means before requesting its fraction.
        internal static double Fraction(double start, double end, double value)
        {
            bool ascending = start < end;
            if (ascending ? value <= start : value >= start) return 0;
            if (ascending ? value >= end : value <= end) return 1;

            // Subtracting finite endpoints of opposite sign can overflow.
            double width = end - start;
            if (double.IsInfinity(width))
                return (value / 2 - start / 2) / (end / 2 - start / 2);

            return (value - start) / width;
        }

        internal static double Interpolate(double start, double end, double amount)
        {
            if (amount <= 0) return start;
            if (amount >= 1) return end;
            return start * (1 - amount) + end * amount;
        }
    }
}
