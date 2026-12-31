using System;

namespace Fossing.Utilities
{
    public static class MinTimeSpan
    {
        /// <summary>
        /// Returns the smaller signed duration, comparing negative values before zero.
        /// </summary>
        public static TimeSpan Get(TimeSpan first, TimeSpan second)
        {
            return first < second ? first : second;
        }
    }
}
