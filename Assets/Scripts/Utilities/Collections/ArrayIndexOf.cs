using System;

namespace Fossing.Utilities
{
    public static class ArrayIndexOf
    {
        /// <summary>
        /// Finds the first matching array index using default equality; returns minus one if absent
        /// and rejects null.
        /// </summary>
        public static int Find<T>(T[] source, T value)
        {
            if (source == null) throw new ArgumentNullException("source");
            return Array.IndexOf(source, value);
        }
    }
}
