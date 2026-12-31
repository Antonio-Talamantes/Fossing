using System;

namespace Fossing.Utilities
{
    public static class FormatHoursMinutesSeconds
    {
        /// <summary>
        /// Formats elapsed time as hh:mm:ss without wrapping at midnight. Fractional seconds are
        /// truncated.
        /// </summary>
        public static string Format(TimeSpan value)
        {
            return ElapsedTime.Format(value, includeHours: true);
        }
    }
}
