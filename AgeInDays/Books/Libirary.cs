using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignments.Books
{
    internal class Libirary
    {

        List<Book> books = new List<Book>();
        public bool checkIfUniqueName(string name)
        {
             bool isRepeated = false;
            isRepeated = books.Exists(b => b.name == name);
            return isRepeated;
        }
        public void AddBook(string name)
        {   
          
            books.Add(new Book {name = name});
        }
        public void printBooks()
        {
           Console.WriteLine($"Books in the library:{String.Join("", books.Select(b => b.name))}");
        }
        public void removeBook(string name)
        {
            Book bookToRemove = books.Find(b => b.name == name);
            books.Remove(bookToRemove);
        }
    }
}
