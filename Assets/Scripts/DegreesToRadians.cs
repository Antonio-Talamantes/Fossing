using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Converts finite degree measurements to radians.</summary>
    public static class DegreesToRadians
    {
        /// <summary>Converts finite degree measurements to radians.</summary>
        public static double Convert(double degrees)
        {
            if (double.IsNaN(degrees) || double.IsInfinity(degrees)) throw new ArgumentOutOfRangeException("degrees");
            return degrees * (Math.PI / 180.0);
        }
    }
}
