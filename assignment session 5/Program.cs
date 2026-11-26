using System;

namespace BookAssignment
{
    // Enum for Task 4
    enum Genre { Fiction, NonFiction, Science }

    class Book
    {
        // Task 1: private field - accessible ONLY inside the Book class
        private string password = "secret";

        // Task 2: internal field - accessible anywhere inside the same assembly (project)
        internal int copiesInStock = 5;

        // Task 3: public field - accessible from anywhere
        public string Title;

        // Task 4: Genre property
        public Genre Genre { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Book book = new Book();

            Console.WriteLine("Copies in stock:" +book.copiesInStock);
         
            book.Title = "C#";
            Console.WriteLine("Title: "+book.Title);

            book.Genre = Genre.Science;
            Console.WriteLine("Genre: "+book.Genre);

            Console.WriteLine((int)Genre.Fiction);
            Console.WriteLine((int)Genre.NonFiction);
            Console.WriteLine((int)Genre.Science);
          
            int genreNumber = 1;
            Genre fromNumber = (Genre)genreNumber;
            Console.WriteLine(fromNumber);
          
            Genre genre = Genre.Fiction;
            string genreAsString = genre.ToString();
            Console.WriteLine(genreAsString); 

            string genreText = "Science";
            Genre parsed = (Genre)Enum.Parse(typeof(Genre), genreText);
            Console.WriteLine(parsed);

            string invalidText = "mystery";
            if (Enum.TryParse(invalidText, out Genre result))
            {
                Console.WriteLine(result);
            }
            else
            {
                Console.WriteLine("unknown genre");
            }
        }
    }
}
