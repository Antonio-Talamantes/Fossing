using System;

namespace Fossing.Utilities
{
    public static class IsWeekend
    {
        /// <summary>
        /// Checks for Saturday or Sunday using the supplied calendar date.
        /// </summary>
        public static bool Check(DateTime value)
        {
            return value.DayOfWeek == DayOfWeek.Saturday || value.DayOfWeek == DayOfWeek.Sunday;
        }
    }
}
