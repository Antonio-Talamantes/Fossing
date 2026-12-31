using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Tests a character for AsciiControl membership; non-ASCII characters return false.</summary>
    public static class IsAsciiControl
    {
        /// <summary>Tests a character for AsciiControl membership; non-ASCII characters return false.</summary>
        public static bool Check(char value) { return value <= '\u001f' || value == '\u007f'; }
    }
}
