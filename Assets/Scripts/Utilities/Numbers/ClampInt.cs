using System;

namespace Fossing.Utilities
{
    public static class ClampInt
    {
        /// <summary>
        /// Clamps an integer to inclusive bounds; rejects reversed bounds.
        /// </summary>
        public static int Clamp(int value, int minimum, int maximum)
        {
            if (minimum > maximum) throw new ArgumentException("Minimum exceeds maximum.");
            return value < minimum ? minimum : (value > maximum ? maximum : value);
        }
    }
}
