using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Clamps finite numbers to inclusive finite bounds; rejects reversed bounds and nonfinite inputs.</summary>
    public static class ClampDouble
    {
        /// <summary>Clamps finite numbers to inclusive finite bounds; rejects reversed bounds and nonfinite inputs.</summary>
        public static double Clamp(double value, double minimum, double maximum)
        {
            if (double.IsNaN(value) || double.IsInfinity(value)) throw new ArgumentOutOfRangeException("value");
            if (double.IsNaN(minimum) || double.IsInfinity(minimum)) throw new ArgumentOutOfRangeException("minimum");
            if (double.IsNaN(maximum) || double.IsInfinity(maximum)) throw new ArgumentOutOfRangeException("maximum");
            if (minimum > maximum) throw new ArgumentException("Minimum exceeds maximum.");
            return value < minimum ? minimum : (value > maximum ? maximum : value);
        }
    }
}
