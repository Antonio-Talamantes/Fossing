using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Tests a character for AsciiPrintable membership; non-ASCII characters return false.</summary>
    public static class IsAsciiPrintable
    {
        /// <summary>Tests a character for AsciiPrintable membership; non-ASCII characters return false.</summary>
        public static bool Check(char value) { return value >= ' ' && value <= '~'; }
    }
}
