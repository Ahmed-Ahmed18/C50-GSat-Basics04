using System.Drawing;
using System.Reflection;
using System.Security.Cryptography;
using static System.Runtime.InteropServices.JavaScript.JSType;

class Program
{
    static void Main(string[] args)
    {
        #region Question1
        //Create a one-dimensional array double[] prices with the values 25.5, 40.0, 33.75. Print
        //the second price(index 1).

        //double[] prices = { 25.5, 40.0, 33.75 };
        //Console.WriteLine(prices[1]);
        #endregion

        #region Question2
        //Create a 2x2 multidimensional array int[,] shelfCopies where shelf 0 has 3, 5 copies and
        //shelf 1 has 1, 4 copies.Print the number of copies on shelf 1, slot 0.

        //int[,] shelfCopies = { { 3, 5 }, { 1, 4 } };

        //Console.WriteLine(shelfCopies[1, 0]);

        #endregion

        #region Question3
        //Write a method called PrintWelcomeMessage that takes no parameters and prints
        //"Welcome to the Library!".Call it from Main.

        //PrintWelcomeMessage();

        #endregion

        #region Question4
        //Write a method PrintBookTitle(string title) that prints "Book title: " + title.Call it with
        //"Clean Code".

        //PrintBookTitle("Clean Code");

        #endregion

        #region Question5
        //Write a method AddBonusPages(int pages) that adds 50 to pages. Call it with a variable
        //int pages = 400; and print pages afterward. What do you expect to see, and why?


        // pages still 400 becuase we passed pages by value(pass by value)
        //int pages = 400;
        //AddBonusPages(pages);
        //Console.WriteLine(pages);

        #endregion


        #region Question6
        //Write a method ApplyDiscount(double[] prices) that subtracts 5 from prices[0].Call it
        //with double[] prices = { 25.5, 40.0 }; and print prices[0] afterward.What do you expect to
        //see, and why?

        // prices[0] will become == 20.5 because we passed reference type double[] by value
        //double[] prices = { 25.5, 40.0 };
        //ApplyDiscount(prices);
        //Console.WriteLine(prices[0]);


        #endregion

        #region Question7
        //Rewrite the method from question 5 as AddBonusPagesByRef(ref int pages) using ref.
        //Call it and print pages afterward. How is the result different from question 5 ?

        // yes result different = 450 becuase we passed value type (int) by reference

        //int pages = 400;
        //AddBonusPages(ref pages);
        //Console.WriteLine(pages);


        #endregion

        #region Question8
        //Write a method ReplaceArray(ref double[] prices) that replaces prices entirely with a
        //new array { 10.0, 12.5, 15.0 }.Call it with your prices array and print prices.Length
        //afterward.

        //double[] prices = {25.0,3.5,14.75};

        //ReplaceArray(ref prices);
        //foreach (double value in prices)
        //{
        //    Console.WriteLine(value);
        //}
        //Console.WriteLine(prices.Length);

        #endregion


        #region Question9
        //Write a method bool TryGetPrice(string title, out double price) that returns true and sets
        //price to 25.5 if title is "Clean Code", otherwise returns false and sets price to 0.Call it 2 and print the price if found

        //if(TryGetPrice("Clean Code",out double price))
        //{
        //    Console.WriteLine("Price: " + price);
        //}
        //else
        //{
        //    Console.WriteLine("Book Not Found");
        //}


        #endregion

        #region Question10
        //Write a method PrintBookInfo(string title, int pages = 300) where pages is optional.Call
        //it once with only a title, and once passing both a title and pages

        //PrintBookInfo("Clean Code");
        //PrintBookInfo("C# Basics", 350);

        #endregion

        #region Question11
        //Using the PrintBookInfo method from the question above, call it by naming the
        //parameters, passing pages before title.

        //PrintBookInfo(pages:350,title:"C# Basics");

        #endregion

        #region Question12
        //Write a method PrintAllTitles(params string[] titles) that prints each title on its own line.
        //Call it with three book titles.

        PrintAllTitles("Clean Code", "C# Basics","OOP");

        #endregion
    }
    //static void PrintWelcomeMessage()
    //{
    //    Console.WriteLine("Welcome to the Library!");
    //}

    //static void PrintBookTitle(string title)
    //{
    //    Console.WriteLine("Book title: " + title);
    //}

    //static int AddBonusPages(int pages)
    //{
    //    return pages += 50;
    //}

    //static double ApplyDiscount(double[] prices)
    //{
    //    return prices[0] -= 5.0;
    //}

    //static int AddBonusPages(ref int pages)
    //{
    //    return pages += 50;
    //}

    //static void ReplaceArray(ref double[] prices)
    //{
    //    prices = new double[] {10.0, 12.5, 15.0 };
    //}

    //static bool TryGetPrice(string title, out double price)
    //{
    //    if(title=="Clean Code")
    //    {
    //        price = 25.5;
    //        return true;
    //    }
    //    price = 0; 
    //    return false;
    //}

    //static void PrintBookInfo(string title, int pages = 300)
    //{
    //    Console.WriteLine($"Book Title: {title}, Pages: {pages}");
    //}

    static void PrintAllTitles(params string[] titles)
    {

        for (int i = 0; i < titles.Length; i++)
        {
            Console.WriteLine($"Title{i + 1}: {titles[i]}");
        }
    }
}