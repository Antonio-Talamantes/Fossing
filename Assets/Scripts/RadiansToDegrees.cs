using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Converts finite radian measurements to degrees; throws if the result overflows.</summary>
    public static class RadiansToDegrees
    {
        /// <summary>Converts finite radian measurements to degrees; throws if the result overflows.</summary>
        public static double Convert(double radians)
        {
            if (double.IsNaN(radians) || double.IsInfinity(radians)) throw new ArgumentOutOfRangeException("radians");
            double result = radians * (180.0 / Math.PI);
            if (double.IsInfinity(result)) throw new OverflowException();
            return result;
        }
    }
}
