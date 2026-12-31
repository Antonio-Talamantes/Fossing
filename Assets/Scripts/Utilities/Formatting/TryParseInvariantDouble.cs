using System.Globalization;

namespace Fossing.Utilities
{
    public static class TryParseInvariantDouble
    {
        /// <summary>
        /// Accepts decimal or scientific notation without grouping. Invalid or nonfinite inputs yield
        /// false and zero.
        /// </summary>
        public static bool TryParse(string value, out double result)
        {
            bool parsed = double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out result);
            if (parsed && !double.IsNaN(result) && !double.IsInfinity(result))
                return true;

            result = 0;
            return false;
        }
    }
}
