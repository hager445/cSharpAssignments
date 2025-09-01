using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignments.OOP.Geometry_System
{
    public class Shape
    {
        public string shapeName;
        public Shape(string shapeName)
        {
            this.shapeName = shapeName;
        }
        public virtual void  getArea()
        {
            Console.WriteLine($"getting shape area from base class!");

        }
    }
}
