using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Tests a character for AsciiUppercase membership; non-ASCII characters return false.</summary>
    public static class IsAsciiUppercase
    {
        /// <summary>Tests a character for AsciiUppercase membership; non-ASCII characters return false.</summary>
        public static bool Check(char value) { return value >= 'A' && value <= 'Z'; }
    }
}
