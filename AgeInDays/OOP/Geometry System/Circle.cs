using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignments.OOP.Geometry_System
{
    public class Circle: Shape
    {
        public float radius;
        public float PI = 3.14f;
        public decimal area;
        public Circle(string shapeName , float radius) : base(shapeName)
        {
            this.radius = radius;
        }
        public override void getArea()
        {
            area = (decimal)(PI * radius * radius);
            Console.WriteLine($"The area of the {base.shapeName} is: {area}");

        }
    }
}
