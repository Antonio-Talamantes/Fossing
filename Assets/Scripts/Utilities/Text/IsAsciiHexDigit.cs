namespace Fossing.Utilities
{
    public static class IsAsciiHexDigit
    {
        /// <summary>
        /// Accepts 0-9 and either case of A-F.
        /// </summary>
        public static bool Check(char value)
        {
            return IsAsciiDigit.Check(value) ||
                   value >= 'A' && value <= 'F' ||
                   value >= 'a' && value <= 'f';
        }
    }
}
