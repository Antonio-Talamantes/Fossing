using System.Collections.Generic;

namespace Fossing.Utilities
{
    public static class RemoveBlankLines
    {
        /// <summary>
        /// Drops blank lines and joins the remaining lines with LF, preserving indentation.
        /// </summary>
        public static string Remove(string value)
        {
            string[] lines = SplitLines.Split(value);
            List<string> retained = new List<string>();
            foreach (string line in lines)
            {
                if (!string.IsNullOrWhiteSpace(line)) retained.Add(line);
            }
            return string.Join("\n", retained.ToArray());
        }
    }
}
