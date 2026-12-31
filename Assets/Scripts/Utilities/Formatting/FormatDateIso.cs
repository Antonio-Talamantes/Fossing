using System;
using System.Globalization;

namespace Fossing.Utilities
{
    public static class FormatDateIso
    {
        /// <summary>
        /// Writes the supplied calendar date as yyyy-MM-dd without changing time zones.
        /// </summary>
        public static string Format(DateTime value)
        {
            return value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        }
    }
}
