using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Creates a new array filled with the supplied value; reference values are shared and negative lengths rejected.</summary>
    public static class ArrayFill
    {
        /// <summary>Creates a new array filled with the supplied value; reference values are shared and negative lengths rejected.</summary>
        public static T[] Create<T>(int length, T value)
        {
            if (length < 0) throw new ArgumentOutOfRangeException("length");
            T[] result = new T[length];
            for (int i = 0; i < length; i++) result[i] = value;
            return result;
        }
    }
}
