namespace Fossing.Utilities
{
    public static class NullToEmpty
    {
        /// <summary>
        /// Converts null strings to empty strings and preserves other strings.
        /// </summary>
        public static string Convert(string value)
        {
            return value ?? string.Empty;
        }
    }
}
