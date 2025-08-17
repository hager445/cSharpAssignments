using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignments.StudentsManagement
{
    internal class AddStudent
    {
         //StudentsList studentsList = new StudentsList();
          
        internal void AddNewStudent(string studentName , StudentsList studentsList)
        {
            studentsList.students.Add(
               
           new Student
           {
                ID = studentsList.students.Count + 1,
                Name = studentName,
            });
            Console.WriteLine($"Student {studentName} added successfully with ID {studentsList.students.Count}.");
        }
    }
}
