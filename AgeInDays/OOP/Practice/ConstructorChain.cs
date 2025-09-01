using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignments.OOP.Practice
{
    public class Human
    {
        public string Name;
        public int ID;
        //public Human(string name, int ID)
        //{
        //    this.Name = name;
        //    this.ID = ID;
        //}
        public override string ToString()
        {
            return $"Name: {Name}, ID: {ID}";
        }
    }
}
