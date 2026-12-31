using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Tests half-open duration ranges for overlap; empty ranges do not overlap and reversed ranges throw.</summary>
    public static class TimeSpansOverlap
    {
        /// <summary>Tests half-open duration ranges for overlap; empty ranges do not overlap and reversed ranges throw.</summary>
        public static bool Check(TimeSpan firstStart, TimeSpan firstEnd, TimeSpan secondStart, TimeSpan secondEnd)
        {
            if (firstStart > firstEnd || secondStart > secondEnd) throw new ArgumentException("Range endpoints are reversed.");
            return firstStart < firstEnd && secondStart < secondEnd && firstStart < secondEnd && secondStart < firstEnd;
        }
    }
}
