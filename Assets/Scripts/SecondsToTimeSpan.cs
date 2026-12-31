using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Converts finite total seconds to a TimeSpan using standard millisecond rounding and overflow checks.</summary>
    public static class SecondsToTimeSpan
    {
        /// <summary>Converts finite total seconds to a TimeSpan using standard millisecond rounding and overflow checks.</summary>
        public static TimeSpan Convert(double value)
        {
            if (double.IsNaN(value) || double.IsInfinity(value)) throw new ArgumentOutOfRangeException("value");
            return TimeSpan.FromSeconds(value);
        }
    }
}
