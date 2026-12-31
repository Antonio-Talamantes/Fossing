using System;

namespace Fossing.Utilities
{
    public static class ClampTimeSpan
    {
        /// <summary>
        /// Clamps a duration to inclusive bounds and rejects reversed bounds.
        /// </summary>
        public static TimeSpan Clamp(TimeSpan value, TimeSpan minimum, TimeSpan maximum)
        {
            if (minimum > maximum) throw new ArgumentException("Minimum exceeds maximum.");
            return value < minimum ? minimum : (value > maximum ? maximum : value);
        }
    }
}
