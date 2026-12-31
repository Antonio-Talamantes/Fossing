using System;

namespace Fossing.Utilities
{
    public static class StartOfWeek
    {
        /// <summary>
        /// Returns Monday midnight of the calendar week, preserving DateTime.Kind.
        /// </summary>
        public static DateTime Get(DateTime value)
        {
            int daysSinceMonday = ((int)value.DayOfWeek + 6) % 7;
            return value.Date.AddDays(-daysSinceMonday);
        }
    }
}
