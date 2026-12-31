using System;

namespace Fossing.Utilities
{
    public static class StartOfDay
    {
        /// <summary>
        /// Returns midnight of the supplied date, preserving DateTime.Kind.
        /// </summary>
        public static DateTime Get(DateTime value)
        {
            return value.Date;
        }
    }
}
