using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Formats nonnegative byte counts using binary units and up to two invariant decimal places.</summary>
    public static class FormatByteCount
    {
        /// <summary>Formats nonnegative byte counts using binary units and up to two invariant decimal places.</summary>
        public static string Format(long bytes)
        {
            if (bytes < 0) throw new ArgumentOutOfRangeException("bytes");
            string[] units = { "B", "KiB", "MiB", "GiB", "TiB", "PiB", "EiB" };
            decimal value = bytes;
            int unit = 0;
            while (value >= 1024 && unit < units.Length - 1) { value /= 1024; unit++; }
            return value.ToString("0.##", CultureInfo.InvariantCulture) + " " + units[unit];
        }
    }
}
