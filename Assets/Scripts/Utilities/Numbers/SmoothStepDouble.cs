using System;

namespace Fossing.Utilities
{
    public static class SmoothStepDouble
    {
        /// <summary>
        /// Applies the cubic smoothstep curve to a finite input clamped to zero through one.
        /// </summary>
        public static double Evaluate(double amount)
        {
            DoubleRange.RequireFinite(amount, "amount");
            double t = Math.Max(0, Math.Min(1, amount));
            return t * t * (3 - 2 * t);
        }
    }
}
