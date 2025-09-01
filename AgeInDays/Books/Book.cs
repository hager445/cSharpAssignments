using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignments.Books
{
    internal class Book
    {
        public string name { get; set; }

        public string ID { get; private set; }
       
        //constructor
        public Book()
        {
            Guid guid = Guid.NewGuid();
            ID = guid.ToString();
        }

    }
   
}
