using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Replaces CRLF, CR, and LF endings with a supplied LF, CRLF, or CR ending; rejects null.</summary>
    public static class NormalizeLineEndings
    {
        /// <summary>Replaces CRLF, CR, and LF endings with a supplied LF, CRLF, or CR ending; rejects null.</summary>
        public static string Normalize(string value, string ending)
        {
            if (value == null) throw new ArgumentNullException("value");
            if (ending != "\n" && ending != "\r\n" && ending != "\r") throw new ArgumentException("A line ending is required.", "ending");
            return value.Replace("\r\n", "\n").Replace('\r', '\n').Replace("\n", ending);
        }
    }
}
