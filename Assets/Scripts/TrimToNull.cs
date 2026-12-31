using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Trims Unicode whitespace and returns null for null or blank input.</summary>
    public static class TrimToNull
    {
        /// <summary>Trims Unicode whitespace and returns null for null or blank input.</summary>
        public static string Trim(string value)
        {
            if (value == null) return null;
            string trimmed = value.Trim();
            return trimmed.Length == 0 ? null : trimmed;
        }
    }
}
