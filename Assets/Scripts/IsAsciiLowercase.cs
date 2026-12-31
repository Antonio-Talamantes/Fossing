using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Tests a character for AsciiLowercase membership; non-ASCII characters return false.</summary>
    public static class IsAsciiLowercase
    {
        /// <summary>Tests a character for AsciiLowercase membership; non-ASCII characters return false.</summary>
        public static bool Check(char value) { return value >= 'a' && value <= 'z'; }
    }
}
