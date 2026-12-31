using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Wraps integers into a nonempty half-open interval using overflow-safe arithmetic.</summary>
    public static class WrapInt
    {
        /// <summary>Wraps integers into a nonempty half-open interval using overflow-safe arithmetic.</summary>
        public static int Wrap(int value, int minimum, int maximumExclusive)
        {
            if (minimum >= maximumExclusive) throw new ArgumentException("The interval must be nonempty.");
            long width = (long)maximumExclusive - minimum;
            long offset = ((long)value - minimum) % width;
            return (int)(minimum + (offset < 0 ? offset + width : offset));
        }
    }
}
