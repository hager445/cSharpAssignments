using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignments.FloatOrInt
{
    internal class CheckIfFloatOrInt
    {
        internal void floatOrInt()
        {
            Console.WriteLine("Enter a number:");
            double inputNumber = double.Parse(Console.ReadLine());
            bool isFloat = inputNumber - Math.Floor((double)inputNumber) != 0;
            if (isFloat ) { Console.WriteLine($"The number {inputNumber} is a float.");
            }
            else
            {
                Console.WriteLine($"The number {inputNumber} is an integer.");
            }
        }
    }
}
