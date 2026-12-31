using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Returns a duration magnitude; TimeSpan.MinValue throws because its positive magnitude is unrepresentable.</summary>
    public static class AbsTimeSpan
    {
        /// <summary>Returns a duration magnitude; TimeSpan.MinValue throws because its positive magnitude is unrepresentable.</summary>
        public static TimeSpan Get(TimeSpan value) { return value.Duration(); }
    }
}
