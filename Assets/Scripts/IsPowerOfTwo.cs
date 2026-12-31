using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Tests whether an integer is a strictly positive power of two.</summary>
    public static class IsPowerOfTwo
    {
        /// <summary>Tests whether an integer is a strictly positive power of two.</summary>
        public static bool Check(int value) { return value > 0 && (value & (value - 1)) == 0; }
    }
}
