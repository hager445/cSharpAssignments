using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignments.StudentsManagement
{
    internal class SortStudents
    {
        //hager omar , sara mostafa
        ReadStudents readStudents = new ReadStudents();

       List<Student> sortedStudents = Enumerable.Repeat<Student>(null, 300).ToList();
        List<Student> sortedStudentsDescending;
        List<Student> sortedStudentsWithoutEmpty;
        string alphabet = "abcdefghijklmnopqrstuvwxyz";

       
        internal void sortStudentsAlphabetically(List<Student> students , int sortBy)
        {
            sortedStudents.Clear();
            sortedStudents = Enumerable.Repeat<Student>(null, 300).ToList();

            for (int i = 0; i < students.Count; i++)


            {
                string studentName = students[i].Name.ToLower();
                Char firstChar = studentName[0];
                int charIndex = alphabet.IndexOf(firstChar);
                Console.WriteLine($"Student {students[i].Name} starts with {firstChar} at index {charIndex}");
                sortedStudents.Insert(charIndex, students[i]);
            }

            sortedStudentsWithoutEmpty = sortedStudents.Where(s => s != null).ToList();
            sortedStudentsDescending =  new List<Student>();
          

            int j = 0;
            for (int i = sortedStudentsWithoutEmpty.Count - 1; i >= 0; i--)
            {
                sortedStudentsDescending.Add(sortedStudentsWithoutEmpty[i]);
                j++;
            }
            if (sortBy == 0)
            {
            readStudents.ShowAllStudents(sortedStudentsWithoutEmpty);

            }
            else
            {
                readStudents.ShowAllStudents(sortedStudentsDescending);
            }
        }
    }
    
}
