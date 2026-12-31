using System;

namespace Fossing.Utilities
{
    public static class AgeInYears
    {
        /// <summary>
        /// Counts birthdays up to the reference date. A leap day birthday falls on February 28 in
        /// other years.
        /// </summary>
        public static int Calculate(DateTime birthDate, DateTime asOf)
        {
            if (asOf.Date < birthDate.Date)
                throw new ArgumentException("The reference date precedes birth.", "asOf");
            int years = asOf.Year - birthDate.Year;
            if (birthDate.Date.AddYears(years) > asOf.Date) years--;
            return years;
        }
    }
}
