using System;

namespace Fossing.Utilities
{
    public static class ArrayCopy
    {
        /// <summary>
        /// Returns a shallow copy of an array.
        /// </summary>
        public static T[] Copy<T>(T[] source)
        {
            if (source == null) throw new ArgumentNullException("source");
            return (T[])source.Clone();
        }
    }
}
