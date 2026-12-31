using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Returns the last representable tick of the supplied calendar day, preserving DateTime.Kind.</summary>
    public static class EndOfDay
    {
        /// <summary>Returns the last representable tick of the supplied calendar day, preserving DateTime.Kind.</summary>
        public static DateTime Get(DateTime value) { return new DateTime(value.Date.Ticks + TimeSpan.TicksPerDay - 1, value.Kind); }
    }
}
