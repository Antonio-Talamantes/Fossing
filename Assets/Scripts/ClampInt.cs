using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Clamps an integer to inclusive bounds; rejects reversed bounds.</summary>
    public static class ClampInt
    {
        /// <summary>Clamps an integer to inclusive bounds; rejects reversed bounds.</summary>
        public static int Clamp(int value, int minimum, int maximum)
        {
            if (minimum > maximum) throw new ArgumentException("Minimum exceeds maximum.");
            return value < minimum ? minimum : (value > maximum ? maximum : value);
        }
    }
}
