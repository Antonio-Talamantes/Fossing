using System;

namespace Fossing.Utilities
{
    public static class TimeSpansOverlap
    {
        /// <summary>
        /// Checks two half-open duration ranges. Empty ranges and ranges that only touch do not
        /// overlap.
        /// </summary>
        public static bool Check(TimeSpan firstStart, TimeSpan firstEnd, TimeSpan secondStart, TimeSpan secondEnd)
        {
            if (firstStart > firstEnd || secondStart > secondEnd)
                throw new ArgumentException("Range endpoints are reversed.");
            return firstStart < firstEnd && secondStart < secondEnd && firstStart < secondEnd && secondStart < firstEnd;
        }
    }
}
