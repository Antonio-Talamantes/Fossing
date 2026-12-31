namespace Fossing.Utilities
{
    public static class LerpDouble
    {
        /// <summary>
        /// Interpolates finite endpoints with an amount clamped to zero through one.
        /// </summary>
        public static double Interpolate(double start, double end, double amount)
        {
            DoubleRange.RequireFinite(start, "start");
            DoubleRange.RequireFinite(end, "end");
            DoubleRange.RequireFinite(amount, "amount");
            return DoubleRange.Interpolate(start, end, amount);
        }
    }
}
