namespace Fossing.Utilities
{
    public static class IsPowerOfTwo
    {
        /// <summary>
        /// Accepts positive integers with exactly one set bit, including one.
        /// </summary>
        public static bool Check(int value)
        {
            return value > 0 && (value & (value - 1)) == 0;
        }
    }
}
