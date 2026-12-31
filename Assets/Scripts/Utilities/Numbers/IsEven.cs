namespace Fossing.Utilities
{
    public static class IsEven
    {
        /// <summary>
        /// Tests whether an integer is divisible by two, including zero.
        /// </summary>
        public static bool Check(int value)
        {
            return value % 2 == 0;
        }
    }
}
