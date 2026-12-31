using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Returns a shallow copy of an array; rejects null.</summary>
    public static class ArrayCopy
    {
        /// <summary>Returns a shallow copy of an array; rejects null.</summary>
        public static T[] Copy<T>(T[] source)
        {
            if (source == null) throw new ArgumentNullException("source");
            return (T[])source.Clone();
        }
    }
}
