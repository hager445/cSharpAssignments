using Assignments.AgeInDays;
using Assignments.Books;
using Assignments.FloatOrInt;
using Assignments.Interval;
using Assignments.MathExpression;
using Assignments.OOP.Banking_System;
using Assignments.OOP.Geometry_System;
using Assignments.OOP.Payroll_System;
using Assignments.OOP.Practice;
using Assignments.RightWrongComparison;
//using Assignments.SortNumbers;
using Assignments.StudentsManagement;
using Assignments.TwoIntervals;
using System;
using System.Security.Cryptography.X509Certificates;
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
            //manageStudents();
            //displayLibirary();
            //===============================
            //OOP
            //startGeometrySystem();
            //startPayrollSystem();
            //startBankingSystem();
            practice();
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
            bool isEqual = mathExp.calculateExp();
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
        static void displayLibirary()

        {
            Operations libiraryOperations = new Operations();
            while (true)
            {
                libiraryOperations.displayLibirary();

            }

        }
        static void startGeometrySystem()
        {
            Shape square = new Square("Square");
            Shape circle = new Circle("Circle", 5);
            Shape rectangle = new Rectangle("Rectangle", 4, 6);
            Rectangle rectangle1 = new Rectangle("Rectangle", 4, 6);
            Rectangle rectangle2 = new Rectangle("Rectangle", 8, 10);
            Shape newRectangle = rectangle1 + rectangle2;
            //===============================================

            static void getShapeArea(Shape shape)
            {
                shape.getArea();
            }
            getShapeArea(square);
            getShapeArea(circle);
            getShapeArea(rectangle);
            getShapeArea(newRectangle);

        }
        //===============
        static void startPayrollSystem()
        {
            Manager manager = new Manager("Sales", "Alice", 5000);
            Employee developer = new Developer("C#", "Mark", 50000);
            Employee combinedEmployee = manager + developer;
            manager.GetDetails();
            developer.GetDetails();
            combinedEmployee.GetDetails();

        }
        public static void startBankingSystem()
        {
            BankAccount savingAccount = new SavingAccount(5, 12345, 1000);
            BankAccount currentAccount = new CurrentAccount(12500, 1000);
            performWithdrawal(savingAccount, 500);
            performWithdrawal(currentAccount, 5000);
        }
        public static void performWithdrawal(BankAccount account, decimal amount)
        {
            account.Withdraw(amount);
        }
        public static void practice()
        {
            Human h1 = new Human();
            h1.Name = "John";
            h1.ID = 101;
            string msg = h1.ToString();
            Console.WriteLine(h1);
        }

    }
}


