namespace Books
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, Book lovers!");

            BookManager bookManager = new BookManager();
            bool programIsRunning = true;

            while (programIsRunning)
            {
                MenuHelpers.ShowMenu();
                Console.Write("Choose from 1-4: ");
                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        bookManager.AddBook();
                        break;
                    case "2":
                        bookManager.PrintInfoAboutAllBooks();
                        break;
                    case "3":
                        Console.WriteLine("Search book by Tittle ");
                        string searchTitle = Console.ReadLine();
                        bookManager.FindBook(searchTitle);
                        break;
                    case "4":
                        Console.WriteLine("Goodbye!");
                        programIsRunning = false;
                        return;
                    default:
                        Console.WriteLine("Invalid choice. Try again");
                        break;
                }
            }




        }
    }
}
