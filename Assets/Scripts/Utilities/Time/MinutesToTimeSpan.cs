using System;

namespace Fossing.Utilities
{
    public static class MinutesToTimeSpan
    {
        /// <summary>
        /// Converts fractional minutes using the runtime rounding rules of TimeSpan.FromMinutes.
        /// </summary>
        public static TimeSpan Convert(double value)
        {
            DoubleRange.RequireFinite(value, "value");
            return TimeSpan.FromMinutes(value);
        }
    }
}
