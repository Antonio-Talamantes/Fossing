namespace Fossing.Utilities
{
    public static class IsAsciiLetter
    {
        /// <summary>
        /// Matches uppercase and lowercase English letters without accented variants.
        /// </summary>
        public static bool Check(char value)
        {
            return IsAsciiUppercase.Check(value) || IsAsciiLowercase.Check(value);
        }
    }
}
