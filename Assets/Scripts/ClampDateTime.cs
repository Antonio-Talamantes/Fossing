using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Clamps a date by ticks to inclusive bounds; preserves the selected value including its Kind and rejects reversed bounds.</summary>
    public static class ClampDateTime
    {
        /// <summary>Clamps a date by ticks to inclusive bounds; preserves the selected value including its Kind and rejects reversed bounds.</summary>
        public static DateTime Clamp(DateTime value, DateTime minimum, DateTime maximum)
        {
            if (minimum > maximum) throw new ArgumentException("Minimum exceeds maximum.");
            return value < minimum ? minimum : (value > maximum ? maximum : value);
        }
    }
}
