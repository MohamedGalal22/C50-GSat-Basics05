using Microsoft.VisualBasic;
using System.Drawing;
using System.Reflection;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Assignment4_5C_Basics
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q01
            ////Create a one-dimensional array double[] prices with the values 25.5, 40.0, 33.75. Print
            //// the second price(index 1)
            //double[] prices = { 25.5, 40.0, 33.75 };
            //Console.WriteLine(prices[1].ToString("F2")); 
            #endregion

            #region Q02
            ////Create a 2x2 multidimensional array int[,] shelfCopies where shelf 0 has 3, 5 copies and
            //// shelf 1 has 1, 4 copies.Print the number of copies on shelf 1, slot 0.
            //int[,] shelfCopies = { { 3, 5 },
            //                       { 1, 4 } };
            //Console.WriteLine(shelfCopies[1, 0]);
            #endregion

            #region Q03
            ////Write a method called PrintWelcomeMessage that takes no parameters and prints
            //// "Welcome to the Library!".Call it from Main.
            //Book.PrintWelcomeMessage(); 
            #endregion

            #region Q04
            ////Write a method PrintBookTitle(string title) that prints "Book title: " + title. Call it with
            //// "Clean Code".
            //Book.PrintBookTitle("Clean Code"); 
            #endregion

            #region Q05
            ////Write a method AddBonusPages(int pages) that adds 50 to pages. Call it with a variable
            //// int pages = 400; and print pages afterward. What do you expect to see, and why? 
            //int pages = 400;
            //Console.WriteLine(pages); // 400
            //Book.AddBonusPages(pages); // 450
            //Console.WriteLine(pages); // 400
            //// Why: The method adds 50 to the local parameter 'pages',
            ////   but this does not affect the original 'pages' variable in Main (pass by value).
            #endregion

            #region Q06
            ////Write a method ApplyDiscount(double[] prices) that subtracts 5 from prices[0]. Call it
            //// with double[] prices = { 25.5, 40.0 }; and print prices[0] afterward.What do you expect to
            //// see, and why? 
            //double[] prices = { 25.5, 40.0 };
            //Console.WriteLine(prices[0]); // 25.5
            //Book.ApplyDiscount(prices); // 20.5
            //Console.WriteLine(prices[0]); // 20.5
            //// Why: The method modifies the contents of the array, which is a reference type,
            //// so the change is reflected in the original array.
            #endregion

            #region Q07
            ////Rewrite the method from question 5 as AddBonusPagesByRef(ref int pages) using ref.
            //// Call it and print pages afterward. How is the result different from question 5 ? 
            //int pages = 400;
            //Console.WriteLine(pages); // 400
            //Book.AddBonusPagesByRef(ref pages); // 450
            //Console.WriteLine(pages); // 450
            //// Why: The method uses the ref keyword, which allows it to modify the original variable in Main,
            ////  so the change is reflected in the original 'pages' variable.
            #endregion

            #region Q08
            ////Write a method ReplaceArray(ref double[] prices) that replaces prices entirely with a
            //// new array { 10.0, 12.5, 15.0 }.Call it with your prices array and print prices.Length afterward.
            //double[] prices = { 25.5, 40.0 };
            //Book.ReplaceArray(ref prices);
            //Console.WriteLine(prices.Length); // 3
            //// Why: The method uses the ref keyword, which allows it to replace the original array with a new one.
            #endregion

            #region Q09
            ////Write a method bool TryGetPrice(string title, out double price) that returns true and sets
            //// price to 25.5 if title is "Clean Code", otherwise returns false and sets price to 0.Call it
            //// and print the price if found
            //double price;
            //bool found = Book.TryGetPrice("Clean Code", out price);
            //if (found)
            //{
            //    Console.WriteLine("Price is found = " + price);
            //}
            //else
            //{
            //    Console.WriteLine("Price not found");
            //}
            #endregion

            #region Q10
            ////Write a method PrintBookInfo(string title, int pages = 300) where pages is optional. Call
            //// it once with only a title, and once passing both a title and pages.
            //Book.PrintBookInfo("OOP");
            //Book.PrintBookInfo("Design Patterns", 400);
            #endregion

            #region Q11
            ////Using the PrintBookInfo method from the question above, call it by naming the
            //// parameters, passing pages before title
            //Book.PrintBookInfo(pages: 400, title: "SQL");
            #endregion

            #region Q12
            ////Write a method PrintAllTitles(params string[] titles) that prints each title on its own line.
            //// Call it with three book titles.
            //Book.PrintAllTitles("Clean Code", "Design Patterns", "OOP");
            #endregion

            // ------ Assignment 5 ------

            #region Q13
            ////Add a private string password = "secret"; field to a Book class. Try to print it from Main
            //// (outside the class). What happens, and why?
            //Book book = new Book();
            ////book.password;  ==> Error
            //// Why: The password field is private, so it cannot be accessed from outside the Book class.
            #endregion

            #region Q14
            ////Add an internal int copiesInStock = 5; field to Book. Print it from Main. Does it compile? Why ?
            //Book book = new Book();
            //Console.WriteLine(book.copiesInStock);
            //// Yes, it compiles and prints 5 because Book and Main are located within the same assembly (project).
            #endregion

            #region Q15
            ////Add a public string Title; field to Book. Set it and print it from Main.
            //Book book = new Book();
            //book.Title = "OOP";
            //Console.WriteLine(book.Title);
            #endregion

            #region Q16
            ////Declare an enum Genre { Fiction, NonFiction, Science }. Add a Genre property to Book,
            //// assign it Genre.Science, and print it.
            //Book book = new Book();
            //book.Genre = Genre.Science;
            //Console.WriteLine(book.Genre);
            #endregion

            #region Q17
            ////Using the Genre enum above, print the underlying int value of
            //// Genre.Fiction, Genre.NonFiction, and Genre.Science by casting each to int.
            //Console.WriteLine((int)Genre.Fiction);
            //Console.WriteLine((int)Genre.NonFiction);
            //Console.WriteLine((int)Genre.Science);
            #endregion

            #region Q18
            ////Given int genreNumber = 1;, cast it into a Genre value and print the result.
            //int genreNumber = 1;
            //Genre gener = (Genre)genreNumber;
            //Console.WriteLine(gener);
            #endregion

            #region Q19
            ////Given Genre genre = Genre.Fiction;, convert it into a string using ToString() and print it.
            //Genre genre = Genre.Fiction;
            //Console.WriteLine(genre.ToString());
            #endregion

            #region Q20
            ////Given string genreText = "Science";, convert it into a Genre value using Enum.Parse() and print the result.
            //string genreText = "Science";
            //Genre genre = Enum.Parse<Genre>(genreText);
            //Console.WriteLine(genre);
            #endregion

            #region Q21
            //Given string genreText = "Mystery"; (not a valid Genre value), use Enum.TryParse() to
            // attempt the conversion.Print "Unknown genre" if it fails.
            string genreText = "Mystery";
            if (Enum.TryParse(genreText,out Genre genre))
            {
                Console.WriteLine(genre);
            }
            else
            {
                Console.WriteLine("Unknown genre");
            }
            #endregion
        }
    }
}
