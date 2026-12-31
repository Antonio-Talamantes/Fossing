using System;

namespace Fossing.Utilities
{
    public static class SecondsToTimeSpan
    {
        /// <summary>
        /// Converts fractional seconds using the runtime rounding rules of TimeSpan.FromSeconds.
        /// </summary>
        public static TimeSpan Convert(double value)
        {
            DoubleRange.RequireFinite(value, "value");
            return TimeSpan.FromSeconds(value);
        }
    }
}
