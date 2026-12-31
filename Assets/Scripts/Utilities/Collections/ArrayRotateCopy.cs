using System;

namespace Fossing.Utilities
{
    public static class ArrayRotateCopy
    {
        /// <summary>
        /// Returns a rotated array copy; positive offsets rotate right and negative offsets rotate
        /// left.
        /// </summary>
        public static T[] Rotate<T>(T[] source, int offset)
        {
            if (source == null) throw new ArgumentNullException("source");
            T[] result = new T[source.Length];
            if (source.Length == 0) return result;
            int shift = offset % source.Length;
            if (shift < 0) shift += source.Length;

            // Split once at the wrap point instead of taking a remainder for every element.
            int split = source.Length - shift;
            Array.Copy(source, split, result, 0, shift);
            Array.Copy(source, 0, result, shift, split);
            return result;
        }
    }
}
