using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Assignments.MathExpression
{
    internal class MathExp
    {
        internal bool calculateExp()
        {
            string input = Console.ReadLine();
            string pattern = @"\s*(\+|\*|\-|=)\s*";
            string[] statement = Regex.Split(input, pattern, RegexOptions.IgnoreCase);
            int leftSide = int.Parse(statement[0].Trim());
            string statementOperator = statement[1].Trim();
            int rightSide = int.Parse(statement[2].Trim());
            int result = int.Parse(statement[statement.Length-1].Trim());
            bool isEquals = false;
     
            switch (statementOperator)
            {
                case "+":
                    return isEquals = leftSide + rightSide == result ? true : false;

                case "*":
                    return isEquals = leftSide * rightSide == result ? true : false;

                case "-":
                    return isEquals = leftSide - rightSide == result ? true : false;

                default:
                    return false;
            }

         
        }
    }
}
