namespace Fossing.Utilities
{
    public static class IsAsciiPrintable
    {
        /// <summary>
        /// Includes space, letters, digits and punctuation, ending at the tilde.
        /// </summary>
        public static bool Check(char value)
        {
            return value >= ' ' && value <= '~';
        }
    }
}
