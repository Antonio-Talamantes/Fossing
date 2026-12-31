using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Returns the first day of a calendar month at midnight, preserving DateTime.Kind.</summary>
    public static class StartOfMonth
    {
        /// <summary>Returns the first day of a calendar month at midnight, preserving DateTime.Kind.</summary>
        public static DateTime Get(DateTime value) { return new DateTime(value.Year, value.Month, 1, 0, 0, 0, value.Kind); }
    }
}
