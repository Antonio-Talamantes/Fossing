using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Tests a character for AsciiWhitespace membership; non-ASCII characters return false.</summary>
    public static class IsAsciiWhitespace
    {
        /// <summary>Tests a character for AsciiWhitespace membership; non-ASCII characters return false.</summary>
        public static bool Check(char value) { return value == ' ' || value >= '\t' && value <= '\r'; }
    }
}
