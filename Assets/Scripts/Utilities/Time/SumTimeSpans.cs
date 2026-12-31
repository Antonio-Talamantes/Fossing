using System;
using System.Collections.Generic;

namespace Fossing.Utilities
{
    public static class SumTimeSpans
    {
        /// <summary>
        /// Sums durations with checked tick arithmetic; an empty sequence yields zero and null is
        /// rejected.
        /// </summary>
        public static TimeSpan Sum(IEnumerable<TimeSpan> values)
        {
            if (values == null) throw new ArgumentNullException("values");
            long ticks = 0;
            foreach (TimeSpan value in values)
            {
                ticks = checked(ticks + value.Ticks);
            }
            return new TimeSpan(ticks);
        }
    }
}
