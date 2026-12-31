using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Parses signed invariant integers with optional surrounding whitespace; failures return false and zero.</summary>
    public static class TryParseInvariantInt
    {
        /// <summary>Parses signed invariant integers with optional surrounding whitespace; failures return false and zero.</summary>
        public static bool TryParse(string value, out int result)
        {
            return int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out result);
        }
    }
}
