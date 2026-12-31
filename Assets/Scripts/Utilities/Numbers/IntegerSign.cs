namespace Fossing.Utilities
{
    public static class IntegerSign
    {
        /// <summary>
        /// Returns minus one, zero, or one for the sign of an integer.
        /// </summary>
        public static int Get(int value)
        {
            return value < 0 ? -1 : (value > 0 ? 1 : 0);
        }
    }
}
