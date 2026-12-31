using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Compares finite numbers using a nonnegative finite absolute tolerance.</summary>
    public static class ApproximatelyEqual
    {
        /// <summary>Compares finite numbers using a nonnegative finite absolute tolerance.</summary>
        public static bool Compare(double first, double second, double tolerance)
        {
            if (double.IsNaN(first) || double.IsInfinity(first)) throw new ArgumentOutOfRangeException("first");
            if (double.IsNaN(second) || double.IsInfinity(second)) throw new ArgumentOutOfRangeException("second");
            if (double.IsNaN(tolerance) || double.IsInfinity(tolerance)) throw new ArgumentOutOfRangeException("tolerance");
            if (tolerance < 0) throw new ArgumentOutOfRangeException("tolerance");
            return Math.Abs(first - second) <= tolerance;
        }
    }
}
