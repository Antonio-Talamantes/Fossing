namespace Fossing.Utilities
{
    public static class TrimToNull
    {
        /// <summary>
        /// Trims Unicode whitespace and returns null for null or blank input.
        /// </summary>
        public static string Trim(string value)
        {
            if (value == null) return null;
            string trimmed = value.Trim();
            return trimmed.Length == 0 ? null : trimmed;
        }
    }
}
