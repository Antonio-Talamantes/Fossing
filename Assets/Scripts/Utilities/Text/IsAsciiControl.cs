namespace Fossing.Utilities
{
    public static class IsAsciiControl
    {
        /// <summary>
        /// Recognizes the first 32 ASCII codes and DEL (127).
        /// </summary>
        public static bool Check(char value)
        {
            return value <= '\u001f' || value == '\u007f';
        }
    }
}
