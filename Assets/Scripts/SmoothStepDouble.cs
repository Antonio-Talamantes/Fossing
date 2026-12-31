using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Applies the cubic smoothstep curve to a finite input clamped to zero through one.</summary>
    public static class SmoothStepDouble
    {
        /// <summary>Applies the cubic smoothstep curve to a finite input clamped to zero through one.</summary>
        public static double Evaluate(double amount)
        {
            if (double.IsNaN(amount) || double.IsInfinity(amount)) throw new ArgumentOutOfRangeException("amount");
            double t = Math.Max(0, Math.Min(1, amount));
            return t * t * (3 - 2 * t);
        }
    }
}
