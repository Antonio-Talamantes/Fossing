using System;

namespace Fossing.Utilities
{
    public static class ClampDateTime
    {
        /// <summary>
        /// Compares ticks against inclusive bounds and keeps the DateTime.Kind of the selected value.
        /// </summary>
        public static DateTime Clamp(DateTime value, DateTime minimum, DateTime maximum)
        {
            if (minimum > maximum) throw new ArgumentException("Minimum exceeds maximum.");
            return value < minimum ? minimum : (value > maximum ? maximum : value);
        }
    }
}
