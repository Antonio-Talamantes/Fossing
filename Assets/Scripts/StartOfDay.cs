using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Returns midnight of the supplied date, preserving DateTime.Kind.</summary>
    public static class StartOfDay
    {
        /// <summary>Returns midnight of the supplied date, preserving DateTime.Kind.</summary>
        public static DateTime Get(DateTime value) { return value.Date; }
    }
}
