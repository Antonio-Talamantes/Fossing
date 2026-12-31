using System;

namespace Fossing.Utilities
{
    public static class NextPowerOfTwo
    {
        /// <summary>
        /// Rounds up to a power of two. Zero returns one. Values above 2^30 overflow Int32.
        /// </summary>
        public static int Compute(int value)
        {
            if (value < 0) throw new ArgumentOutOfRangeException("value");
            const int largestPower = 1 << 30;
            if (value > largestPower)
                throw new OverflowException("No Int32 power of two can represent the result.");

            int result = 1;
            while (result < value) result <<= 1;
            return result;
        }
    }
}
