using System;

namespace Fossing.Utilities
{
    public static class WrapInt
    {
        /// <summary>
        /// Wraps an index from minimum (inclusive) to maximumExclusive (exclusive), including
        /// negative offsets.
        /// </summary>
        public static int Wrap(int value, int minimum, int maximumExclusive)
        {
            if (minimum >= maximumExclusive)
                throw new ArgumentException("The interval must be nonempty.");
            long width = (long)maximumExclusive - minimum;
            long offset = ((long)value - minimum) % width;
            return (int)(minimum + (offset < 0 ? offset + width : offset));
        }
    }
}
