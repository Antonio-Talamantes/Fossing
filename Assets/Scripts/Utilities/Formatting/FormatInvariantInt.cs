using System.Globalization;

namespace Fossing.Utilities
{
    public static class FormatInvariantInt
    {
        /// <summary>
        /// Formats an integer with invariant culture and no digit grouping.
        /// </summary>
        public static string Format(int value)
        {
            return value.ToString(CultureInfo.InvariantCulture);
        }
    }
}
