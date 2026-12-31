using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Returns a rotated array copy; positive offsets rotate right and negative offsets rotate left.</summary>
    public static class ArrayRotateCopy
    {
        /// <summary>Returns a rotated array copy; positive offsets rotate right and negative offsets rotate left.</summary>
        public static T[] Rotate<T>(T[] source, int offset)
        {
            if (source == null) throw new ArgumentNullException("source");
            T[] result = new T[source.Length];
            if (source.Length == 0) return result;
            int shift = offset % source.Length;
            if (shift < 0) shift += source.Length;
            for (int i = 0; i < source.Length; i++) result[(int)(((long)i + shift) % source.Length)] = source[i];
            return result;
        }
    }
}
