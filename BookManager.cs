using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Books
{
    public class BookManager
    {
        // Attributes in the class
        public List<Book> allBooksInThisLibrary = new List<Book>();

        public BookManager()
        {
            // Constructor logic if needed
            // Dummy data för testning
            Book book1 = new Book { Title = "1984", Writer = "George Orwell", Year = 1949 };
            Book book2 = new Book { Title = "To Kill a Mockingbird", Writer = "Harper Lee", Year = 1960 };
            allBooksInThisLibrary.Add(book1);
            allBooksInThisLibrary.Add(book2);

        }


        // Methods in the class
        public void AddBook()
        {
            Book newBook = new Book();
            Console.Write("Enter the Book Tittle: ");
            newBook.Title = Console.ReadLine();
            Console.Write("Enter author ");
            newBook.Writer = Console.ReadLine();
            Console.Write("Enter published year: ");
            newBook.Year = int.Parse(Console.ReadLine());
            allBooksInThisLibrary.Add(newBook);
        }

        public void PrintInfoAboutAllBooks()
        {
            foreach (var book in allBooksInThisLibrary)
            {
                Console.WriteLine($"Titel: {book.Title}, Writer: {book.Writer}, YearPublished: {book.Year}");
            }
        }

        public Book FindBook(string bookTitle)
        {
            Book foundBook = allBooksInThisLibrary.FirstOrDefault(booken => booken.Title.Equals(bookTitle, StringComparison.OrdinalIgnoreCase));
            Console.WriteLine(foundBook != null ? $"Title: {foundBook.Title}, Writer: {foundBook.Writer}, YearPublished: {foundBook.Year}" : "Bok not found.");
            return foundBook;
        }

    }
}

