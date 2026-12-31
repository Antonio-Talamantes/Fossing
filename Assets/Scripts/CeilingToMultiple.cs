using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Rounds a finite value up to a positive finite step; nonfinite intermediate results throw.</summary>
    public static class CeilingToMultiple
    {
        /// <summary>Rounds a finite value up to a positive finite step; nonfinite intermediate results throw.</summary>
        public static double Round(double value, double step)
        {
            if (double.IsNaN(value) || double.IsInfinity(value)) throw new ArgumentOutOfRangeException("value");
            if (double.IsNaN(step) || double.IsInfinity(step)) throw new ArgumentOutOfRangeException("step");
            if (step <= 0) throw new ArgumentOutOfRangeException("step");
            double result = Math.Ceiling(value / step) * step;
            if (double.IsNaN(result) || double.IsInfinity(result)) throw new OverflowException();
            return result;
        }
    }
}
