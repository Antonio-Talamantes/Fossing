using System;

namespace Fossing.Utilities
{
    public static class RadiansToDegrees
    {
        /// <summary>
        /// Converts finite radian measurements to degrees; throws if the result overflows.
        /// </summary>
        public static double Convert(double radians)
        {
            DoubleRange.RequireFinite(radians, "radians");
            double result = radians * (180.0 / Math.PI);
            if (double.IsInfinity(result)) throw new OverflowException();
            return result;
        }
    }
}
