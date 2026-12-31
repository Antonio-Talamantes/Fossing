using System;

namespace Fossing.Utilities
{
    public static class MaxTimeSpan
    {
        /// <summary>
        /// Returns the greater signed duration. For example, -1 second is greater than -2 seconds.
        /// </summary>
        public static TimeSpan Get(TimeSpan first, TimeSpan second)
        {
            return first > second ? first : second;
        }
    }
}
