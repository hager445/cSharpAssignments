using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignments.StudentsManagement
{
    internal class ReadStudents
    {
            //StudentsList studentsList = new StudentsList();
        internal void ShowAllStudents(List<Student> students)
        {
            string studentsData = "";
            foreach (var student in students)
            {
                studentsData += $"{student.ID}.{student.Name}  ";
            }

            Console.WriteLine("List of Students:");
            Console.WriteLine($"{studentsData}");
            Console.WriteLine($"{students.Count}");


        }
    }
}
