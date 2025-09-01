using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignments.OOP.Payroll_System
{
    public class Employee
    {
        public string Name;
        public int Salary;
        public Employee(string Name , int Salary)
        {
            this.Name = Name;
            this.Salary = Salary;
        }

        public virtual void GetDetails()
        {
            Console.WriteLine($"from Employee Class :");
            Console.WriteLine($"Employee Name: {Name}, Salary: {Salary}");
        }
        public static Employee operator +(Employee emp1, Employee emp2)
        {
            //Employee e1 = (Employee)emp1;
            Employee emp = new Employee("", 0);
            emp.Name = emp1.Name + " & " + emp2.Name;
            emp.Salary = emp1.Salary + emp2.Salary;
            return emp;
        }
    }
}
