using System;

namespace Fossing.Utilities
{
    public static class ArraySwapCopy
    {
        /// <summary>
        /// Returns a copy with two validated indices swapped, leaving the input unchanged.
        /// </summary>
        public static T[] Swap<T>(T[] source, int first, int second)
        {
            if (source == null) throw new ArgumentNullException("source");
            if (first < 0 || first >= source.Length)
                throw new ArgumentOutOfRangeException("first");
            if (second < 0 || second >= source.Length)
                throw new ArgumentOutOfRangeException("second");
            T[] result = (T[])source.Clone();
            result[first] = source[second];
            result[second] = source[first];
            return result;
        }
    }
}
