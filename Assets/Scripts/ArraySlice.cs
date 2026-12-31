using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Copies a validated start-and-count slice without modifying its source.</summary>
    public static class ArraySlice
    {
        /// <summary>Copies a validated start-and-count slice without modifying its source.</summary>
        public static T[] Slice<T>(T[] source, int start, int count)
        {
            if (source == null) throw new ArgumentNullException("source");
            if (start < 0 || start > source.Length) throw new ArgumentOutOfRangeException("start");
            if (count < 0 || count > source.Length - start) throw new ArgumentOutOfRangeException("count");
            T[] result = new T[count];
            Array.Copy(source, start, result, 0, count);
            return result;
        }
    }
}
