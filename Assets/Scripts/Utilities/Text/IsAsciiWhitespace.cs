namespace Fossing.Utilities
{
    public static class IsAsciiWhitespace
    {
        /// <summary>
        /// Recognizes space and the ASCII control characters from tab through carriage return.
        /// </summary>
        public static bool Check(char value)
        {
            return value == ' ' || value >= '\t' && value <= '\r';
        }
    }
}
