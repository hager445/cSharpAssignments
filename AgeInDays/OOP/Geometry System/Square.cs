using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignments.OOP.Geometry_System
{
    public class Square : Shape
    {
        public Square(string shapeName) : base(shapeName)
        {
           
        }
        public new void getArea()
        {
            
            Console.WriteLine($"This method wont work!");

        }
    }
}
