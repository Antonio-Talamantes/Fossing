using System;
using System.Globalization;

namespace Fossing.Utilities
{
    internal static class ElapsedTime
    {
        internal static string Format(TimeSpan value, bool includeHours)
        {
            // Divide first so even TimeSpan.MinValue has a representable magnitude.
            long seconds = Math.Abs(value.Ticks / TimeSpan.TicksPerSecond);
            string sign = value.Ticks < 0 ? "-" : "";
            if (includeHours)
            {
                return string.Format(CultureInfo.InvariantCulture, "{0}{1:D2}:{2:D2}:{3:D2}",
                    sign, seconds / 3600, seconds / 60 % 60, seconds % 60);
            }

            return string.Format(CultureInfo.InvariantCulture, "{0}{1:D2}:{2:D2}",
                sign, seconds / 60, seconds % 60);
        }
    }
}
