using System;

namespace Fossing.Utilities
{
    public static class ApproximatelyEqual
    {
        /// <summary>
        /// Compares finite numbers using a nonnegative finite absolute tolerance.
        /// </summary>
        public static bool Compare(double first, double second, double tolerance)
        {
            DoubleRange.RequireFinite(first, "first");
            DoubleRange.RequireFinite(second, "second");
            DoubleRange.RequireFinite(tolerance, "tolerance");
            if (tolerance < 0) throw new ArgumentOutOfRangeException("tolerance");
            return Math.Abs(first - second) <= tolerance;
        }
    }
}
