using System;

namespace Fossing.Utilities
{
    public static class EndOfMonth
    {
        /// <summary>
        /// Returns the final tick of the month without advancing past December 9999.
        /// </summary>
        public static DateTime Get(DateTime value)
        {
            int day = DateTime.DaysInMonth(value.Year, value.Month);
            DateTime lastDay = new DateTime(value.Year, value.Month, day, 0, 0, 0, value.Kind);
            return lastDay.AddTicks(TimeSpan.TicksPerDay - 1);
        }
    }
}
