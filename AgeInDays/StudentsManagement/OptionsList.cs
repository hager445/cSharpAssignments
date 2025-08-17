using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignments.StudentsManagement
{
    internal class OptionsList
    {
        ReadStudents readStudents = new ReadStudents();
        AddStudent addStudent = new AddStudent();
        RemoveStudent removeStudent = new RemoveStudent();
        SearchStudent searchStudent = new   SearchStudent();
        SortStudents sortStudents = new   SortStudents();
        //======================
        StudentsList studentsList = new StudentsList();

        internal enum Options
        {
            None = 0,
            AddNew,
            Read,
            Remove,
            Search,
            Sort,
            Exit
        }
        internal void showOptions()
        {
            Console.WriteLine(@"
             1. Add Student
             2. Show All Students
             3. Delete Student
             4. Search Student by Name
             5. Sort Students Alphabetically
             6. Exit
              ");
            int optionsInput = int.Parse(Console.ReadLine());
            Options selectedOption = (Options)optionsInput;
            if (selectedOption == Options.AddNew)
            {
                Console.WriteLine(@"Type the student name :");
                string studentName = Console.ReadLine();
                addStudent.AddNewStudent(studentName, studentsList);

            }
            else if (selectedOption == Options.Read)
            {
                readStudents.ShowAllStudents(studentsList.students);
            }
            else if (selectedOption == Options.Remove)
            {
                Console.WriteLine(@"Type the student name you want to remove :");
                string studentName = Console.ReadLine();
                int studentIndex = studentsList.students.FindIndex(s => s.Name == studentName);
                removeStudent.RemoveStudentByIndex(studentIndex, studentsList);
            }
            else if (selectedOption == Options.Search)
            {
                Console.WriteLine(@"Type the student name you want to search with :");
                string studentName = Console.ReadLine();
                searchStudent.SearchStudentByName(studentName, studentsList);
            }
            else if (selectedOption == Options.Sort)
            {
                Console.WriteLine(@"Type 0 if ascending , 1 if descending");
                string sortBy = Console.ReadLine();

                sortStudents.sortStudentsAlphabetically(studentsList.students, int.Parse(sortBy));
            }
            else if (selectedOption == Options.Exit)
            {
                Console.WriteLine("Exiting the program. Goodbye!");
                Environment.Exit(0);
            }
            else
            {
                Console.WriteLine("Invalid option selected. Please try again.");
            }

            }
    }
}
