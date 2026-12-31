using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Joins nonnull, nonempty strings while preserving whitespace-only entries; rejects null source or separator.</summary>
    public static class JoinNonEmpty
    {
        /// <summary>Joins nonnull, nonempty strings while preserving whitespace-only entries; rejects null source or separator.</summary>
        public static string Join(IEnumerable<string> values, string separator)
        {
            if (values == null) throw new ArgumentNullException("values");
            if (separator == null) throw new ArgumentNullException("separator");
            List<string> nonempty = new List<string>();
            foreach (string value in values) if (!string.IsNullOrEmpty(value)) nonempty.Add(value);
            return string.Join(separator, nonempty.ToArray());
        }
    }
}
