using System.Runtime.ConstrainedExecution;
using System.Text.RegularExpressions;
using System.Threading.Channels;
using static System.Net.WebRequestMethods;

namespace Library_Management_System
{
    public class Book
    {
        public string? Title { get; set; }
        public string? Author { get; set; }
        public int Year { get; set; }
        public string? Genre { get; set; }
        public double Rating { get; set; }

        public override string ToString()
        {
            return $"{Title} by {Author} | {Year} | {Genre} | Rating: {Rating}";
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            #region Instructions
            /* 

             Library Management System
             A console app that manages a collection of books.  

            Each book has:

             1.Title
             2.Author
             3.Year
             4.Genre(Fiction, NonFiction, Science, History)
             5.Rating(1–5)

             The app must:

             1.Let the user add books(user input, stored in a List)
             2.Display all books sorted by rating descending
             3.Find top 3 highest rated books
             4.Show average rating of the whole library
             5.Filter by genre — user picks a genre, app shows matching books
             6.Show how many books exist per genre(GroupBy)
             7.Find all books published after a year the user enters

             */
            #endregion
            var books = new List<Book>();
            Console.WriteLine("Welcome to the Library Management System!");
            string menu = "Choose an Action: \n1.Add a Book (Add) " +
                "\n2. Display all books sorted by Rating (Rating)" +
                "\n3. Top 3 (Top)" +
                "\n4. Average Rating (Average)" +
                "\n5. Filter by genre - (Genre Filter)" +
                "\n6. Show all books grouped by (Genre)" +
                "\n6. Search by Year - (Year)" +
                "\n7. Quit (Exit)";
            Console.WriteLine(menu);
           
            bool hasExited = false;
            while (!hasExited)
            {
                string menuInput = Console.ReadLine().ToLower().Trim();
                Console.WriteLine(menu);
                switch (menuInput)
                {
                    case "add":
                        Book newBook = new Book();
                        Console.WriteLine("Enter Title");
                        newBook.Title = Console.ReadLine();
                        Console.WriteLine("Enter Author");
                        newBook.Author = Console.ReadLine();
                        Console.WriteLine("Enter Year");
                        newBook.Year =Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine("Enter Genre");
                        newBook.Genre = Console.ReadLine();
                        newBook.Rating = Convert.ToDouble(Console.ReadLine());
                        books.Add(newBook);
                        break;

                    case "rating":
                        var rating = books.OrderByDescending(x => x.Rating);
                        Console.WriteLine($"Books Sorted by the Rating: " +
                            $"{String.Join("\n",rating)}");
                        break;
                    case "top":
                        var topThree = books.OrderByDescending(x => x.Rating).Take(3);
                        Console.WriteLine($"Top Three Books: {string.Join("\n",topThree)}");

                        break; 
                    case "average":

                        var average = books.Average(x => x.Rating);
                        Console.WriteLine($"Average Rating:{average}");

                        break; 
                    case "genre filter":
                        Console.WriteLine("Enter Genre");
                        string switchGenre = Console.ReadLine().ToLower().Trim();
                        var genreFilter = books.Where(x => x.Genre.ToLower()==switchGenre);
                        Console.WriteLine($"Results: {string.Join("\n", genreFilter)}");


                        break;
                    case "genre":
                        var genre = books.GroupBy(x => x.Genre);
                        foreach (var item in genre)
                        {
                            Console.WriteLine($"Genre: {item.Key} {item.Count()} Book(s)");
                        }

                        break;
                    case "year":
                        Console.WriteLine("enter a Year");
                        int yearSearch = Convert.ToInt32(Console.ReadLine());
                        var year = books.Where(x => x.Year > yearSearch);
                        Console.WriteLine($"Result:\n{string.Join("\n", year)}");

                        break;

                    case "exit":
                        hasExited = true;
                        break;

                    default:
                        Console.WriteLine("Invalid Input, Try Again");
                        break;
                }
            }

            
        }
    }
}
