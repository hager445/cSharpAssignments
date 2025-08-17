using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignments.TwoIntervals
{
    internal class CheckBounderies
    {
        internal void checkBoundaries()
        {   
            Console.WriteLine("Give the 2 intervals in one line.");
            string input = Console.ReadLine();
            string[] statement = input.Split(new string[] { "", " " }, StringSplitOptions.RemoveEmptyEntries);
            int r1 = int.Parse(statement[1].Trim()) >= int.Parse(statement[0].Trim()) ? int.Parse(statement[1].Trim()) : int.Parse(statement[0].Trim());
            int l2 = int.Parse(statement[2].Trim()) <= int.Parse(statement[3].Trim()) ? int.Parse(statement[2].Trim()) : int.Parse(statement[3].Trim());
            if (l2 <=r1)
            {
                Console.WriteLine($" the boundaries of their intersection. {r1} {l2}");
            }
            else
            {
                Console.WriteLine($" the boundaries of their intersection.is -1");

            }

        }
    }
}
