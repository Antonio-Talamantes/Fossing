using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Checks whether a string is null, empty, or entirely Unicode whitespace.</summary>
    public static class IsBlank
    {
        /// <summary>Checks whether a string is null, empty, or entirely Unicode whitespace.</summary>
        public static bool Check(string value) { return string.IsNullOrWhiteSpace(value); }
    }
}
