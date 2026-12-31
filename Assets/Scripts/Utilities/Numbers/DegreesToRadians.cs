using System;

namespace Fossing.Utilities
{
    public static class DegreesToRadians
    {
        /// <summary>
        /// Converts finite degree measurements to radians.
        /// </summary>
        public static double Convert(double degrees)
        {
            DoubleRange.RequireFinite(degrees, "degrees");
            return degrees * (Math.PI / 180.0);
        }
    }
}
