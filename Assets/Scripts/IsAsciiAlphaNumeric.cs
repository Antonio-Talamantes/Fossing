using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Tests a character for AsciiAlphaNumeric membership; non-ASCII characters return false.</summary>
    public static class IsAsciiAlphaNumeric
    {
        /// <summary>Tests a character for AsciiAlphaNumeric membership; non-ASCII characters return false.</summary>
        public static bool Check(char value) { return value >= 'A' && value <= 'Z' || value >= 'a' && value <= 'z' || value >= '0' && value <= '9'; }
    }
}
