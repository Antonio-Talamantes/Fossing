using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Finds the last matching array index using default equality; returns minus one if absent and rejects null.</summary>
    public static class ArrayLastIndexOf
    {
        /// <summary>Finds the last matching array index using default equality; returns minus one if absent and rejects null.</summary>
        public static int Find<T>(T[] source, T value)
        {
            if (source == null) throw new ArgumentNullException("source");
            return Array.LastIndexOf(source, value);
        }
    }
}
