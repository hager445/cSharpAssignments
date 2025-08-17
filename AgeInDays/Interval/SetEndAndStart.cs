using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignments.Interval
{
    internal static class SetEndAndStart
    {
        internal static void setIntervalRange(int target)
        {
            CheckOperation checkOperation = new CheckOperation();
            int[][] multiIntervalsList = new int[4][]
            {
                 new int[] { 0, 25 },
    new int[] { 25, 50 },
    new int[] { 50, 75 },
    new int[] { 75, 100 }
            }
            ;
            int[] result = new int[2];
            for (int i = 0; i < multiIntervalsList.Length; i++)
            {
                result = multiIntervalsList[i];
                checkOperation.checkInterval(result, target);
            }
            
        }
    }
}
