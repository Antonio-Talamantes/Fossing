using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Returns the shorter of two signed durations.</summary>
    public static class MinTimeSpan
    {
        /// <summary>Returns the shorter of two signed durations.</summary>
        public static TimeSpan Get(TimeSpan first, TimeSpan second) { return first < second ? first : second; }
    }
}
