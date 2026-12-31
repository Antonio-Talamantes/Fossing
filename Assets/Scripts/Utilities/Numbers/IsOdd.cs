namespace Fossing.Utilities
{
    public static class IsOdd
    {
        /// <summary>
        /// Tests whether an integer is odd, including negative values.
        /// </summary>
        public static bool Check(int value)
        {
            return value % 2 != 0;
        }
    }
}
