namespace Fossing.Utilities
{
    public static class IsAsciiUppercase
    {
        /// <summary>
        /// Matches an uppercase letter from A through Z.
        /// </summary>
        public static bool Check(char value)
        {
            return value >= 'A' && value <= 'Z';
        }
    }
}
