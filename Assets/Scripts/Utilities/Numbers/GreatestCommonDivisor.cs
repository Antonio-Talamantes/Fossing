using System;

namespace Fossing.Utilities
{
    public static class GreatestCommonDivisor
    {
        /// <summary>
        /// Returns the nonnegative greatest common divisor. Two zero arguments return zero.
        /// </summary>
        public static long Compute(int first, int second)
        {
            long a = Math.Abs((long)first), b = Math.Abs((long)second);
            while (b != 0)
            {
                long remainder = a % b;
                a = b;
                b = remainder;
            }
            return a;
        }
    }
}
