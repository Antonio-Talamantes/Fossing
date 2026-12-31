using System;

namespace Fossing.Utilities
{
    public static class DateRangesOverlap
    {
        /// <summary>
        /// Checks whether two half-open date ranges share any ticks. Touching or empty ranges do not
        /// overlap.
        /// </summary>
        public static bool Check(DateTime firstStart, DateTime firstEnd, DateTime secondStart, DateTime secondEnd)
        {
            if (firstStart > firstEnd || secondStart > secondEnd)
                throw new ArgumentException("Range endpoints are reversed.");
            return firstStart < firstEnd && secondStart < secondEnd && firstStart < secondEnd && secondStart < firstEnd;
        }
    }
}
