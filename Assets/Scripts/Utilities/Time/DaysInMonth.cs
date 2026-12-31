using System;

namespace Fossing.Utilities
{
    public static class DaysInMonth
    {
        /// <summary>
        /// Returns the Gregorian month length using standard DateTime year and month validation.
        /// </summary>
        public static int Get(int year, int month)
        {
            return DateTime.DaysInMonth(year, month);
        }
    }
}
