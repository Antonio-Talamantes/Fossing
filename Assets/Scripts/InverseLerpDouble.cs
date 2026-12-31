using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Returns a clamped interpolation amount for finite endpoints; equal endpoints produce zero.</summary>
    public static class InverseLerpDouble
    {
        /// <summary>Returns a clamped interpolation amount for finite endpoints; equal endpoints produce zero.</summary>
        public static double Compute(double start, double end, double value)
        {
            if (double.IsNaN(start) || double.IsInfinity(start)) throw new ArgumentOutOfRangeException("start");
            if (double.IsNaN(end) || double.IsInfinity(end)) throw new ArgumentOutOfRangeException("end");
            if (double.IsNaN(value) || double.IsInfinity(value)) throw new ArgumentOutOfRangeException("value");
            if (start == end) return 0;
            if (start < end) { if (value <= start) return 0; if (value >= end) return 1; }
            else { if (value >= start) return 0; if (value <= end) return 1; }
            double width = end - start;
            return double.IsInfinity(width) ? (value / 2 - start / 2) / (end / 2 - start / 2) : (value - start) / width;
        }
    }
}
