using System;

namespace Fossing.Utilities
{
    public static class EndOfDay
    {
        /// <summary>
        /// Returns the last representable tick of the supplied calendar day, preserving
        /// DateTime.Kind.
        /// </summary>
        public static DateTime Get(DateTime value)
        {
            return value.Date.AddTicks(TimeSpan.TicksPerDay - 1);
        }
    }
}
