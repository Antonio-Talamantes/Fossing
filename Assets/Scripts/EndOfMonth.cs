using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Returns the last tick of a calendar month, preserving DateTime.Kind and supporting December 9999.</summary>
    public static class EndOfMonth
    {
        /// <summary>Returns the last tick of a calendar month, preserving DateTime.Kind and supporting December 9999.</summary>
        public static DateTime Get(DateTime value)
        {
            DateTime lastDay = new DateTime(value.Year, value.Month, DateTime.DaysInMonth(value.Year, value.Month), 0, 0, 0, value.Kind);
            return new DateTime(lastDay.Ticks + TimeSpan.TicksPerDay - 1, value.Kind);
        }
    }
}
