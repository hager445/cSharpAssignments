using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignments.StudentsManagement
{
    internal class RemoveStudent
    {
        internal void RemoveStudentByIndex(int studentIndex , StudentsList studentsList)
        {
            studentsList.students.RemoveAt(studentIndex);
            Console.WriteLine($"Student with ID {studentIndex + 1} removed successfully.");
        }
    }
}
