using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Splits CRLF, CR, and LF line endings while preserving empty and trailing lines; rejects null.</summary>
    public static class SplitLines
    {
        /// <summary>Splits CRLF, CR, and LF line endings while preserving empty and trailing lines; rejects null.</summary>
        public static string[] Split(string value)
        {
            if (value == null) throw new ArgumentNullException("value");
            return value.Replace("\r\n", "\n").Replace('\r', '\n').Split(new[] { '\n' }, StringSplitOptions.None);
        }
    }
}
