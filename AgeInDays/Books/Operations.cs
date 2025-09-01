using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Assignments.Books
{
    internal class Operations
    {
        Libirary libirary = new Libirary();
        public void displayLibirary()
        {
            Console.WriteLine("welcome to our small libirary :");
            Console.WriteLine("For Adding a new book choose 1 , For Removing a book choose 2 , For displaying books choose 3 ");
            int choice = Convert.ToInt32(Console.ReadLine());
            if (choice == 1)
            {
                addNewBook();
            }
            else if (choice == 2)
            {
                removeBook();
            }
            else if (choice == 3)
            {
                libirary.printBooks();
            }
            else
            {
                Console.WriteLine("Invalid choice , please try again!");
                displayLibirary();
            }
        }
        public void addNewBook()
        {
            Console.WriteLine("Please Insert the book name :");
            string bookName = Console.ReadLine();
            if (libirary.checkIfUniqueName(bookName))
            {
                Console.WriteLine("Book with this name is already exist. try again!");
                addNewBook();
                return;
            }
            libirary.AddBook(bookName);
            Console.WriteLine("your book has been added successfully!");

        }
        public void removeBook()
        {
            Console.WriteLine("Please Insert the book name :");
            string bookName = Console.ReadLine();
            libirary.removeBook(bookName);
            Console.WriteLine("your book has been removed successfully!");

        }
    }
}
