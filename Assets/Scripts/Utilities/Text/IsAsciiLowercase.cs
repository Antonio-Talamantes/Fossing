namespace Fossing.Utilities
{
    public static class IsAsciiLowercase
    {
        /// <summary>
        /// Matches a lowercase letter from a through z.
        /// </summary>
        public static bool Check(char value)
        {
            return value >= 'a' && value <= 'z';
        }
    }
}
