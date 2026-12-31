using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Returns the Gregorian month length using standard DateTime year and month validation.</summary>
    public static class DaysInMonth
    {
        /// <summary>Returns the Gregorian month length using standard DateTime year and month validation.</summary>
        public static int Get(int year, int month) { return DateTime.DaysInMonth(year, month); }
    }
}
