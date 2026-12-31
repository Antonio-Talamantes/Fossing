namespace Fossing.Utilities
{
    public static class IsAsciiDigit
    {
        /// <summary>
        /// Matches the ten digits 0 through 9, excluding digits from other scripts.
        /// </summary>
        public static bool Check(char value)
        {
            return value >= '0' && value <= '9';
        }
    }
}
