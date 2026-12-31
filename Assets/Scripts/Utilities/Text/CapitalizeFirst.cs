using System.Globalization;

namespace Fossing.Utilities
{
    public static class CapitalizeFirst
    {
        /// <summary>
        /// Uppercases the first text element using invariant casing. Preserves null and empty
        /// strings.
        /// </summary>
        public static string Capitalize(string value)
        {
            if (string.IsNullOrEmpty(value)) return value;
            string first = StringInfo.GetNextTextElement(value);
            return first.ToUpperInvariant() + value.Substring(first.Length);
        }
    }
}
