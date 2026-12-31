using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Concatenates two arrays into a new array using checked length arithmetic; rejects null.</summary>
    public static class ArrayConcat
    {
        /// <summary>Concatenates two arrays into a new array using checked length arithmetic; rejects null.</summary>
        public static T[] Concat<T>(T[] first, T[] second)
        {
            if (first == null) throw new ArgumentNullException("first");
            if (second == null) throw new ArgumentNullException("second");
            T[] result = new T[checked(first.Length + second.Length)];
            Array.Copy(first, result, first.Length);
            Array.Copy(second, 0, result, first.Length, second.Length);
            return result;
        }
    }
}
