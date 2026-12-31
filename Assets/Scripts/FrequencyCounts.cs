using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Counts sequence values using default equality and checked counts; rejects a null sequence or null elements.</summary>
    public static class FrequencyCounts
    {
        /// <summary>Counts sequence values using default equality and checked counts; rejects a null sequence or null elements.</summary>
        public static Dictionary<T, int> Count<T>(IEnumerable<T> source)
        {
            if (source == null) throw new ArgumentNullException("source");
            Dictionary<T, int> result = new Dictionary<T, int>();
            foreach (T value in source)
            {
                if ((object)value == null) throw new ArgumentException("Null elements cannot be dictionary keys.", "source");
                int count; result.TryGetValue(value, out count); result[value] = checked(count + 1);
            }
            return result;
        }
    }
}
