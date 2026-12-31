using System;

namespace Fossing.Utilities
{
    public static class FormatBoolean
    {
        /// <summary>
        /// Formats a boolean using caller-supplied labels; rejects null labels.
        /// </summary>
        public static string Format(bool value, string trueText, string falseText)
        {
            if (trueText == null) throw new ArgumentNullException("trueText");
            if (falseText == null) throw new ArgumentNullException("falseText");
            return value ? trueText : falseText;
        }
    }
}
