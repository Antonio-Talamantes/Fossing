using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Checks whether a calendar date falls on Saturday or Sunday without timezone conversion.</summary>
    public static class IsWeekend
    {
        /// <summary>Checks whether a calendar date falls on Saturday or Sunday without timezone conversion.</summary>
        public static bool Check(DateTime value) { return value.DayOfWeek == DayOfWeek.Saturday || value.DayOfWeek == DayOfWeek.Sunday; }
    }
}
