using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Fossing.Utilities
{
    /// <summary>Computes completed calendar years as of a supplied date; February 29 anniversaries fall on February 28 in nonleap years.</summary>
    public static class AgeInYears
    {
        /// <summary>Computes completed calendar years as of a supplied date; February 29 anniversaries fall on February 28 in nonleap years.</summary>
        public static int Calculate(DateTime birthDate, DateTime asOf)
        {
            if (asOf.Date < birthDate.Date) throw new ArgumentException("The reference date precedes birth.", "asOf");
            int years = asOf.Year - birthDate.Year;
            if (birthDate.Date.AddYears(years) > asOf.Date) years--;
            return years;
        }
    }
}
