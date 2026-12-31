using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Interpolates finite endpoints with an amount clamped to zero through one.</summary>
    public static class LerpDouble
    {
        /// <summary>Interpolates finite endpoints with an amount clamped to zero through one.</summary>
        public static double Interpolate(double start, double end, double amount)
        {
            if (double.IsNaN(start) || double.IsInfinity(start)) throw new ArgumentOutOfRangeException("start");
            if (double.IsNaN(end) || double.IsInfinity(end)) throw new ArgumentOutOfRangeException("end");
            if (double.IsNaN(amount) || double.IsInfinity(amount)) throw new ArgumentOutOfRangeException("amount");
            if (amount <= 0) return start;
            if (amount >= 1) return end;
            return start * (1 - amount) + end * amount;
        }
    }
}
