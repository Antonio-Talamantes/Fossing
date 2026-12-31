using System;

namespace Fossing.Utilities
{
    public static class PositiveModulo
    {
        /// <summary>
        /// Returns a remainder between zero (inclusive) and modulus (exclusive), even for negative
        /// inputs.
        /// </summary>
        public static int Compute(int value, int modulus)
        {
            if (modulus <= 0) throw new ArgumentOutOfRangeException("modulus");
            int remainder = value % modulus;
            return remainder < 0 ? remainder + modulus : remainder;
        }
    }
}
