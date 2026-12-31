namespace Fossing.Utilities
{
    public static class IsAsciiPunctuation
    {
        /// <summary>
        /// Matches printable ASCII symbols such as underscores and plus signs, excluding spaces and
        /// letters or digits.
        /// </summary>
        public static bool Check(char value)
        {
            return IsAsciiPrintable.Check(value) && value != ' ' && !IsAsciiAlphaNumeric.Check(value);
        }
    }
}
