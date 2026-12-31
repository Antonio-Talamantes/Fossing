using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Formats a signed duration as total hours, minutes, and seconds, truncating fractional seconds and retaining a negative sign.</summary>
    public static class FormatHoursMinutesSeconds
    {
        /// <summary>Formats a signed duration as total hours, minutes, and seconds, truncating fractional seconds and retaining a negative sign.</summary>
        public static string Format(TimeSpan value)
        {
            long seconds = value.Ticks / TimeSpan.TicksPerSecond;
            if (seconds < 0) seconds = -seconds;
            return (value.Ticks < 0 ? "-" : "") + (seconds / 3600).ToString("D2", CultureInfo.InvariantCulture) + ":" + (seconds / 60 % 60).ToString("D2", CultureInfo.InvariantCulture) + ":" + (seconds % 60).ToString("D2", CultureInfo.InvariantCulture);
        }
    }
}
