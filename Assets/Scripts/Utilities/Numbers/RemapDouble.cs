using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Maps a finite value between finite ranges with clamping; equal source endpoints are rejected.</summary>
    public static class RemapDouble
    {
        /// <summary>Maps a finite value between finite ranges with clamping; equal source endpoints are rejected.</summary>
        public static double Map(double value, double sourceStart, double sourceEnd, double targetStart, double targetEnd)
        {
            if (double.IsNaN(value) || double.IsInfinity(value)) throw new ArgumentOutOfRangeException("value");
            if (double.IsNaN(sourceStart) || double.IsInfinity(sourceStart)) throw new ArgumentOutOfRangeException("sourceStart");
            if (double.IsNaN(sourceEnd) || double.IsInfinity(sourceEnd)) throw new ArgumentOutOfRangeException("sourceEnd");
            if (double.IsNaN(targetStart) || double.IsInfinity(targetStart)) throw new ArgumentOutOfRangeException("targetStart");
            if (double.IsNaN(targetEnd) || double.IsInfinity(targetEnd)) throw new ArgumentOutOfRangeException("targetEnd");
            if (sourceStart == sourceEnd) throw new ArgumentException("Source endpoints must differ.");
            double amount;
            if (sourceStart < sourceEnd && value <= sourceStart || sourceStart > sourceEnd && value >= sourceStart) amount = 0;
            else if (sourceStart < sourceEnd && value >= sourceEnd || sourceStart > sourceEnd && value <= sourceEnd) amount = 1;
            else
            {
                double width = sourceEnd - sourceStart;
                amount = double.IsInfinity(width) ? (value / 2 - sourceStart / 2) / (sourceEnd / 2 - sourceStart / 2) : (value - sourceStart) / width;
            }
            if (amount == 0) return targetStart;
            if (amount == 1) return targetEnd;
            return targetStart * (1 - amount) + targetEnd * amount;
        }
    }
}
