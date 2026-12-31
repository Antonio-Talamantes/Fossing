using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Returns the smallest Int32 power of two at least as large as a nonnegative input; zero yields one and overflow throws.</summary>
    public static class NextPowerOfTwo
    {
        /// <summary>Returns the smallest Int32 power of two at least as large as a nonnegative input; zero yields one and overflow throws.</summary>
        public static int Compute(int value)
        {
            if (value < 0) throw new ArgumentOutOfRangeException("value");
            if (value > 1073741824) throw new OverflowException("No Int32 power of two can represent the result.");
            int result = 1;
            while (result < value) result <<= 1;
            return result;
        }
    }
}
