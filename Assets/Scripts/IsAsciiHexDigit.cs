using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Tests a character for AsciiHexDigit membership; non-ASCII characters return false.</summary>
    public static class IsAsciiHexDigit
    {
        /// <summary>Tests a character for AsciiHexDigit membership; non-ASCII characters return false.</summary>
        public static bool Check(char value) { return value >= '0' && value <= '9' || value >= 'A' && value <= 'F' || value >= 'a' && value <= 'f'; }
    }
}
