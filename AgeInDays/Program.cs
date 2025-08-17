using Assignments.AgeInDays;
using Assignments.FloatOrInt;
using Assignments.Interval;
using Assignments.MathExpression;
using Assignments.RightWrongComparison;
using Assignments.SortNumbers;
using Assignments.StudentsManagement;
using Assignments.TwoIntervals;
using System;
//using cSharpAssignments.simplecalculator;
namespace Assignments
{
    class Program
    {
         
        static void Main(string[] args)
        {
            //calculateAgeInDays();
            //checkInWhichInterval();
            //checkIfFloatOrInt();
            //checkIfRightCompare();
            //mathExp();
            //setBounderies();
            manageStudents();
        }
        static void calculateAgeInDays()
        {
            CalculateAge calculateAge = new CalculateAge();
            Console.WriteLine("Enter your age in days:");   
            int inputAgeInDays = int.Parse(Console.ReadLine());
            calculateAge.CalculateAgeInYears(inputAgeInDays);
       
        }
        static void checkInWhichInterval()
        {
            Console.WriteLine("Enter a number to check the interval:");
            int target = int.Parse(Console.ReadLine());
            SetEndAndStart.setIntervalRange(target);

        }
        static void checkIfFloatOrInt()
        {
          CheckIfFloatOrInt checkIfFloatOrInt = new CheckIfFloatOrInt();
            checkIfFloatOrInt.floatOrInt();
        }
        static void checkIfRightCompare()
        {
          CompareNums compare = new CompareNums();
            string result = compare.compare();
            Console.WriteLine($"The comparison result is: {result}");

        }
        static void mathExp()
        {
            MathExp mathExp = new MathExp();
          bool isEqual =  mathExp.calculateExp();
            Console.WriteLine($"The comparison result is: {isEqual}");

        }
        static void setBounderies()
        {
           CheckBounderies checkBounderies = new CheckBounderies();
            checkBounderies.checkBoundaries();

        }
        static void manageStudents()

        {
           OptionsList optionsList = new OptionsList();
            while (true)
            {
                optionsList.showOptions();
            }

        }
    }
}

