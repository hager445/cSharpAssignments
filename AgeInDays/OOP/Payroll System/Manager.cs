using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignments.OOP.Payroll_System
{
    public class Manager : Employee
    {
        public string Department;
        public Manager(string Department, string Name, int Salary) : base(Name, Salary)
        {
            this.Department = Department;
        }
        public override void GetDetails()
        {
            base.GetDetails();
            Console.WriteLine($"from Manager Class :");
            Console.WriteLine($"Manager Name: {base.Name}, Salary: {base.Salary}, Department: {Department}");
        }
    }
}
