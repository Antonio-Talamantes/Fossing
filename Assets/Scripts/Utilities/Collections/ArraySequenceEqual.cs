using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Compares array elements with default equality; two null arrays compare equal.</summary>
    public static class ArraySequenceEqual
    {
        /// <summary>Compares array elements with default equality; two null arrays compare equal.</summary>
        public static bool Compare<T>(T[] first, T[] second)
        {
            if (ReferenceEquals(first, second)) return true;
            if (first == null || second == null || first.Length != second.Length) return false;
            EqualityComparer<T> comparer = EqualityComparer<T>.Default;
            for (int i = 0; i < first.Length; i++) if (!comparer.Equals(first[i], second[i])) return false;
            return true;
        }
    }
}
