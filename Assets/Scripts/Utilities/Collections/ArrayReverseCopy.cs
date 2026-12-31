using System;

namespace Fossing.Utilities
{
    public static class ArrayReverseCopy
    {
        /// <summary>
        /// Returns a shallow reversed array copy.
        /// </summary>
        public static T[] Reverse<T>(T[] source)
        {
            if (source == null) throw new ArgumentNullException("source");
            T[] result = (T[])source.Clone();
            Array.Reverse(result);
            return result;
        }
    }
}
