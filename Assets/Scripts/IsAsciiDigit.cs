using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Tests a character for AsciiDigit membership; non-ASCII characters return false.</summary>
    public static class IsAsciiDigit
    {
        /// <summary>Tests a character for AsciiDigit membership; non-ASCII characters return false.</summary>
        public static bool Check(char value) { return value >= '0' && value <= '9'; }
    }
}
