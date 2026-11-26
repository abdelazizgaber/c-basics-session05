using System;

enum Genre
{
    Fiction,
    NonFiction,
    Science
}

class Book
{
    private  readonly string password = "secret";
    internal int copiesInStock = 5;
    public  string Title = "";
    public Genre Genre { get; set; }
}

class Program
{
    static void Main()
    {
        Book book = new ();

        // Q01


        Console.WriteLine("Compile-time error: password is private and cannot be accessed from Main.");

        // Q02


        Console.WriteLine(book.copiesInStock);

        // Q03  


        book.Title = "C# Programming";
        Console.WriteLine(book.Title);

        // Q04


        book.Genre = Genre.Science;
        Console.WriteLine(book.Genre);

        // Q05


        Console.WriteLine((int)Genre.Fiction);
        Console.WriteLine((int)Genre.NonFiction);
        Console.WriteLine((int)Genre.Science);

        // Q06


        int genreNumber = 1;
        Genre genreFromNumber = (Genre)genreNumber;
        Console.WriteLine(genreFromNumber);

        // Q07


        Genre genre = Genre.Fiction;
        string genreText1 = genre.ToString();
        Console.WriteLine(genreText1);

        // Q08


        string genreText2 = "Science";
        Genre parsedGenre = Enum.Parse<Genre>(genreText2);
        Console.WriteLine(parsedGenre);

        // Q09


        string genreText3 = "Mystery";

        if (Enum.TryParse<Genre>(genreText3, out Genre result))
        {
            Console.WriteLine(result);
        }
        else
        {
            Console.WriteLine("Unknown genre");
        }
    }
}