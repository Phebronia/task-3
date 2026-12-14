class Task2
{
    static void Main(string[] args)
    {
        //01 Prices
        double[] pricess = { 5.5, 40.0, 33.75 };
        Console.WriteLine(pricess[1]);

        //02 Shelf copies
        int[,] shelfCopies =
        {
            { 3, 5 },
            { 1, 4 }
        };
        Console.WriteLine(shelfCopies[1, 0]);

        //03 Welcome message
        //the call of the function
        PrintWelcomeMessage();

        //04 Book title
        //the call of the function
        PrintBookTitle("Clean Code");

        //05 Bonus pages
        //the call of the function
        int pages = 400;
        AddBonusPages(pages);
        Console.WriteLine(pages);
        /*the output will be 400 because int pages is a value 
         type so the function takes a copy of the number not the value itself*/

        //06 Price discount
        //the call of the function
        double[] prices = { 25.5, 40.0 };
        ApplyDiscount(prices);
        Console.WriteLine(prices[0]);
        /*the output will be 20.5 because the array is Reference type 
          The method receives a copy of the reference, 
          but both references point to the same array, 
          so the changes is made on the same array. */

        //07 Passing an integer by reference
        //the call of the function
        //the pages is declared in question 5
        AddBonusPagesByRef(ref pages);
        Console.WriteLine(pages);
        // The output is 450 because ref allows the method to modify the original variable directly.

        //08 Replacing an array
        //the call of the function
        ReplaceArray(ref prices);
        Console.WriteLine(prices.Length);

        //09 Optional parameters
        //the call of the function
        PrintBookInfo("Harry Potter");
        PrintBookInfo("Clean Code", 450);

        //10 Named arguments
        PrintBookInfo(pages: 450, title: "Clean Code");
    }

    //03 Welcome message
    static void PrintWelcomeMessage()
    {
        Console.WriteLine("Welcome to the Library!");
    }


    //04 Book title
    static void PrintBookTitle(string title)
    {
        Console.WriteLine($"Book title: {title}");
    }

    //05 Bonus pages
    static void AddBonusPages(int pages)
    {
        pages += 50;
    }

    //06 Price discount
    static void ApplyDiscount(double[] prices)
    {
        prices[0] -= 5;
    }

    //07 Passing an integer by reference
    static void AddBonusPagesByRef(ref int pages)
    {
        pages += 50;
    }

    //08 Replacing an array
    static void ReplaceArray(ref double[] prices)
    {
        prices = new double[] { 10.0, 12.5, 15.0 };
    }

    //09 Optional parameters
    static void PrintBookInfo(string title, int pages = 300)
    {
        Console.WriteLine($"Book: {title}, Pages: {pages}");
    }
    
}