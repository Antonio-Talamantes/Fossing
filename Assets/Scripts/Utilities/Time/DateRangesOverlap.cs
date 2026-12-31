using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Tests half-open date ranges for overlap by ticks; empty ranges do not overlap and reversed ranges throw.</summary>
    public static class DateRangesOverlap
    {
        /// <summary>Tests half-open date ranges for overlap by ticks; empty ranges do not overlap and reversed ranges throw.</summary>
        public static bool Check(DateTime firstStart, DateTime firstEnd, DateTime secondStart, DateTime secondEnd)
        {
            if (firstStart > firstEnd || secondStart > secondEnd) throw new ArgumentException("Range endpoints are reversed.");
            return firstStart < firstEnd && secondStart < secondEnd && firstStart < secondEnd && secondStart < firstEnd;
        }
    }
}
