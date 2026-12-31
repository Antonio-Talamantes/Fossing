using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Returns a nonnegative remainder for a strictly positive modulus.</summary>
    public static class PositiveModulo
    {
        /// <summary>Returns a nonnegative remainder for a strictly positive modulus.</summary>
        public static int Compute(int value, int modulus)
        {
            if (modulus <= 0) throw new ArgumentOutOfRangeException("modulus");
            int remainder = value % modulus;
            return remainder < 0 ? remainder + modulus : remainder;
        }
    }
}
