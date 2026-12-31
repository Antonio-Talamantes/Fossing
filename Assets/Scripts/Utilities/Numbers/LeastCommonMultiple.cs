using System;

namespace Fossing.Utilities
{
    public static class LeastCommonMultiple
    {
        /// <summary>
        /// Returns the smallest common positive multiple, or zero if either value is zero.
        /// </summary>
        public static long Compute(int first, int second)
        {
            if (first == 0 || second == 0) return 0;

            long divisor = GreatestCommonDivisor.Compute(first, second);
            return Math.Abs((first / divisor) * second);
        }
    }
}
