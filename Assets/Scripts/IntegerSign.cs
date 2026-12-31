using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Returns minus one, zero, or one for the sign of an integer.</summary>
    public static class IntegerSign
    {
        /// <summary>Returns minus one, zero, or one for the sign of an integer.</summary>
        public static int Get(int value) { return value < 0 ? -1 : (value > 0 ? 1 : 0); }
    }
}
