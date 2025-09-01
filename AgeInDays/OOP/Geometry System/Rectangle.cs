using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignments.OOP.Geometry_System
{
    public class Rectangle :Shape
    {
        public float height;
        public float weight;
        public decimal area;
        public Rectangle(string shapeName , float weight , float height) : base(shapeName)
        {
            this.height = height;
            this.weight = weight;
        }
        public override void getArea()
        {
            area = (decimal)(height * weight);
            Console.WriteLine($"The area of the {base.shapeName} is: {area}");
        }
        public static Rectangle operator +(Rectangle r1, Rectangle r2)
        {
            float weight = r1.weight + r2.weight;
            float height = r1.height + r2.height;
            return new Rectangle("Rectangle",weight, height);   
        }
    }
}
