using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Converts null strings to empty strings and preserves other strings.</summary>
    public static class NullToEmpty
    {
        /// <summary>Converts null strings to empty strings and preserves other strings.</summary>
        public static string Convert(string value) { return value ?? string.Empty; }
    }
}
