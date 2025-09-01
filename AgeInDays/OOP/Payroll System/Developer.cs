using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Assignments.OOP.Payroll_System
{
    public class Developer : Employee
    {
        public string ProgrammingLanguage;
        public Developer(string programmingLanguage, string name, int age) : base(name, age)
        {
            ProgrammingLanguage = programmingLanguage;
        }   
        public new void GetDetails()
        {
            Console.WriteLine($"from Developer Class :");
            Console.WriteLine($"ProgrammingLanguage {ProgrammingLanguage}");
        }
    }
}
