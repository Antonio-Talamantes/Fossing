using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Computes the nonnegative LCM of two integers; a zero input produces zero.</summary>
    public static class LeastCommonMultiple
    {
        /// <summary>Computes the nonnegative LCM of two integers; a zero input produces zero.</summary>
        public static long Compute(int first, int second)
        {
            long a = Math.Abs((long)first), b = Math.Abs((long)second);
            if (a == 0 || b == 0) return 0;
            long x = a, y = b;
            while (y != 0) { long remainder = x % y; x = y; y = remainder; }
            return checked((a / x) * b);
        }
    }
}
