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
            int[,] shelfCopies = { { 3, 5 },
                                   { 1, 4 } };
            Console.WriteLine(shelfCopies[1, 0]); 
            #endregion

        }
    }
}
