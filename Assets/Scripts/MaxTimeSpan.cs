using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Returns the longer of two signed durations.</summary>
    public static class MaxTimeSpan
    {
        /// <summary>Returns the longer of two signed durations.</summary>
        public static TimeSpan Get(TimeSpan first, TimeSpan second) { return first > second ? first : second; }
    }
}
