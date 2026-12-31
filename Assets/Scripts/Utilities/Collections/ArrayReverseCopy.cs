using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Returns a shallow reversed array copy; rejects null.</summary>
    public static class ArrayReverseCopy
    {
        /// <summary>Returns a shallow reversed array copy; rejects null.</summary>
        public static T[] Reverse<T>(T[] source)
        {
            if (source == null) throw new ArgumentNullException("source");
            T[] result = (T[])source.Clone();
            Array.Reverse(result);
            return result;
        }
    }
}
