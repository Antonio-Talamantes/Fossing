using System;
using System.Globalization;

namespace Fossing.Utilities
{
    public static class FormatByteCount
    {
        /// <summary>
        /// Uses binary units (KiB through EiB) and up to two decimal places for nonnegative byte
        /// counts.
        /// </summary>
        public static string Format(long bytes)
        {
            if (bytes < 0) throw new ArgumentOutOfRangeException("bytes");
            string[] units = { "B", "KiB", "MiB", "GiB", "TiB", "PiB", "EiB" };
            decimal value = bytes;
            int unit = 0;
            while (value >= 1024 && unit < units.Length - 1)
            {
                value /= 1024;
                unit++;
            }
            return value.ToString("0.##", CultureInfo.InvariantCulture) + " " + units[unit];
        }
    }
}
