namespace Fossing.Utilities
{
    public static class IsAsciiAlphaNumeric
    {
        /// <summary>
        /// Matches A-Z, a-z or 0-9. Underscores and spaces are excluded.
        /// </summary>
        public static bool Check(char value)
        {
            return IsAsciiLetter.Check(value) || IsAsciiDigit.Check(value);
        }
    }
}
