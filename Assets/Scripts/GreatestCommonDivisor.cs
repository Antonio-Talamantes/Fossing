using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Computes the nonnegative GCD of two integers, including Int32.MinValue; GCD(0, 0) is zero.</summary>
    public static class GreatestCommonDivisor
    {
        /// <summary>Computes the nonnegative GCD of two integers, including Int32.MinValue; GCD(0, 0) is zero.</summary>
        public static long Compute(int first, int second)
        {
            long a = Math.Abs((long)first), b = Math.Abs((long)second);
            while (b != 0) { long remainder = a % b; a = b; b = remainder; }
            return a;
        }
    }
}
