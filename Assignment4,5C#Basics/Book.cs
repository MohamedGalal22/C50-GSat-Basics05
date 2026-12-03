

namespace Assignment4_5C_Basics;

internal class Book
{
    private string password = "secret";

    internal int copiesInStock = 5;

    public string Title = "UnKnown";

    public Genre Genre { get; set; }

    public static void PrintWelcomeMessage()
    {
        Console.WriteLine("Welcome to the Library!");
    }

    public static void PrintBookTitle(string title)
    {
        Console.WriteLine("Book title: " + title);
    }

    public static void AddBonusPages(int pages)
    {
        pages += 50;
    }

    public static void ApplyDiscount(double[] prices)
    {
        prices[0] -= 5;
    }

    public static void AddBonusPagesByRef(ref int pages)
    {
        pages += 50;
    }

    public static void ReplaceArray(ref double[] prices)
    {
        prices = new double[] { 10.0, 12.5, 15.0 };
    }

    public static bool TryGetPrice(string title, out double price)
    {
        if (title == "Clean Code")
        {
            price = 25.5;
            return true;
        }
        else
        {
            price = 0;
            return false;
        }
    }

    public static void PrintBookInfo(string title, int pages = 300)
    {
        Console.WriteLine($"Title : {title}, Pages : {pages}");
    }

    public static void PrintAllTitles(params string[] titles)
    {
        foreach (var title in titles)
        {
            Console.WriteLine(title);
        }
    }
}
