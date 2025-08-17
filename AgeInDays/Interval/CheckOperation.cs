using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignments.Interval
{
    internal class CheckOperation
    {
        internal void checkInterval(int[] range , int target)
        {
            int start = range[0];
            int end = range[1];
            if (target > start && target <= end)
            {
                Console.WriteLine($"The target {target} is within the range of {start} and {end}.");
            }
        }
    }
}
