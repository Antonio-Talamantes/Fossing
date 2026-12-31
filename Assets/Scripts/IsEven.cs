using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Tests whether an integer is evenly divisible by two.</summary>
    public static class IsEven
    {
        /// <summary>Tests whether an integer is evenly divisible by two.</summary>
        public static bool Check(int value) { return value % 2 == 0; }
    }
}
