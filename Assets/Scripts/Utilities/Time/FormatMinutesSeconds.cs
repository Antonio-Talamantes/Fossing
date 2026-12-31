using System;

namespace Fossing.Utilities
{
    public static class FormatMinutesSeconds
    {
        /// <summary>
        /// Formats elapsed time as mm:ss. Minutes can exceed 59. Fractional seconds are truncated.
        /// </summary>
        public static string Format(TimeSpan value)
        {
            return ElapsedTime.Format(value, includeHours: false);
        }
    }
}
