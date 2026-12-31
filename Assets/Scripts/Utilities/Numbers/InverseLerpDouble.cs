namespace Fossing.Utilities
{
    public static class InverseLerpDouble
    {
        /// <summary>
        /// Finds the fraction along a range, clamped to [0, 1]. Equal endpoints return zero.
        /// </summary>
        public static double Compute(double start, double end, double value)
        {
            DoubleRange.RequireFinite(start, "start");
            DoubleRange.RequireFinite(end, "end");
            DoubleRange.RequireFinite(value, "value");
            return start == end ? 0 : DoubleRange.Fraction(start, end, value);
        }
    }
}
