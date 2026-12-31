using System;
using System.Collections.Generic;

namespace Fossing.Utilities
{
    public static class JoinNonEmpty
    {
        /// <summary>
        /// Skips null and empty strings while retaining whitespace-only entries.
        /// </summary>
        public static string Join(IEnumerable<string> values, string separator)
        {
            if (values == null) throw new ArgumentNullException("values");
            if (separator == null) throw new ArgumentNullException("separator");
            List<string> nonempty = new List<string>();
            foreach (string value in values)
            {
                if (!string.IsNullOrEmpty(value)) nonempty.Add(value);
            }
            return string.Join(separator, nonempty.ToArray());
        }
    }
}
