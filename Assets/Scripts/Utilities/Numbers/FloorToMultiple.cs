using System;

namespace Fossing.Utilities
{
    public static class FloorToMultiple
    {
        /// <summary>
        /// Rounds a finite value down to a positive finite step; nonfinite intermediate results
        /// throw.
        /// </summary>
        public static double Round(double value, double step)
        {
            DoubleRange.RequireFinite(value, "value");
            DoubleRange.RequireFinite(step, "step");
            if (step <= 0) throw new ArgumentOutOfRangeException("step");

            // A nonzero quotient can round to signed zero before Floor or Ceiling runs.
            if (value != 0 && Math.Abs(value) < step)
                return value < 0 ? -step : 0;

            double result = Math.Floor(value / step) * step;
            if (double.IsNaN(result) || double.IsInfinity(result))
                throw new OverflowException();
            return result;
        }
    }
}
