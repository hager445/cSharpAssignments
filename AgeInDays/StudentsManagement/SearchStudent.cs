using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignments.StudentsManagement
{
    internal class SearchStudent
    { 
        ReadStudents readStudents = new ReadStudents();
        internal void SearchStudentByName(string studentName, StudentsList studentsList)
        {
            List<Student> searchedStudents = studentsList.students.FindAll(s => s.Name.Contains(studentName));
            readStudents.ShowAllStudents(searchedStudents);
        }
    }
}
