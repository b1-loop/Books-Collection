using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Books
{
    public static class MenuHelpers
    {
        public static void ShowMenu()
        {
           
            Console.WriteLine("1) Add a book");
            Console.WriteLine("2) Show all books");
            Console.WriteLine("3) Search for a book by title");
            Console.WriteLine("4) Exit");
            
        }

    }
}


