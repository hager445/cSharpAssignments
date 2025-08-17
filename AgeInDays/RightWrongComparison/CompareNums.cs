using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignments.RightWrongComparison
{
    internal class CompareNums
    {
        internal string compare()
        {
            string input = Console.ReadLine();
            string[] statement = input.Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
            int leftSide = int.Parse(statement[0].Trim());
            string statementOperator = statement[1].Trim();
            int rightSide = int.Parse(statement[2].Trim());
            string result;
            
            switch (statementOperator)
            {
                case ">":
                    return result = leftSide > rightSide ? "Right" : "Wrong";
                case "<":
                    return result = leftSide < rightSide ? "right" : "wrong";
                case "=":
                    return result = leftSide == rightSide ? "right" : "wrong";
                default:
                    return result = "Invalid operator";
            }
            //Console.WriteLine($"The comparison result is: {result}");
        }
    }
}
