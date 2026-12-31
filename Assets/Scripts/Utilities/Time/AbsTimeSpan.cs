using System;

namespace Fossing.Utilities
{
    public static class AbsTimeSpan
    {
        /// <summary>
        /// Returns the magnitude of a duration. TimeSpan.MinValue has no positive counterpart.
        /// </summary>
        public static TimeSpan Get(TimeSpan value)
        {
            return value.Duration();
        }
    }
}
