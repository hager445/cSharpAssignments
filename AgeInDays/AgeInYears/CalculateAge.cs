using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignments.AgeInDays
{
    internal class CalculateAge
    {
        const int DaysInYear = 365;
        const int DaysInMonth = 30;
        const int DaysInWeek = 7;
        int remaining;
        int AgeInYears; 
        int AgeInMonths; 
        int AgeInWeeks; 
        internal void CalculateAgeInYears(int AgeInDays)
        {
            if (AgeInDays > DaysInYear)
            {
                 AgeInYears = AgeInDays / DaysInYear;
                remaining = AgeInDays % DaysInYear;
                if (remaining != 0)
                {

                    
                    AgeInMonths = (int)Math.Floor((double)remaining / DaysInMonth);
                    remaining = remaining % DaysInMonth;
                    if (remaining  != 0)
                    {



                        AgeInWeeks = (int)Math.Floor((double)remaining / DaysInWeek);
                        remaining = remaining % DaysInWeek;

                    }
                }

            }
            
            Console.WriteLine($"Age in Years: {AgeInYears}, Months: {AgeInMonths}, Weeks: {AgeInWeeks}, Remaining Days: {remaining}");


        }
    }
}
