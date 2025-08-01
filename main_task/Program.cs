using System;

class Program
{
    static void Main(string[] args)
    {
        // Welcome message
        Console.WriteLine("Welcome To Islam Is Carpet Cleaning ^_^");

        // Definition of prices and tax rates
        double small_carpet_price = 25.0;
        double large_carpet_price = 35.0;
        double tax_rate = 0.06;

        // Request a number of small rugs
        Console.WriteLine("Please enter the number of small carpets to clean:");
        string smallInput = Console.ReadLine();
        int smallcarpets = int.Parse(smallInput);

        // Request a large number of rugs
        Console.WriteLine("Please enter the number of large carpets to clean:");
        string largeInput = Console.ReadLine();
        int largecarpets = int.Parse(largeInput);

        // Cost calculation
        double smallcost = smallcarpets * small_carpet_price;
        double largecost = largecarpets * large_carpet_price;
        double totalcost = smallcost + largecost;
        double tax = totalcost * tax_rate;
        double totalEstimate = totalcost + tax;

        // Print estimate
        Console.WriteLine("\nEstimate for carpet cleaning service");
        Console.WriteLine($"Number of small carpets: {smallcarpets}");
        Console.WriteLine($"Number of large carpets: {largecarpets}");
        Console.WriteLine($"Price per small room: ${small_carpet_price:F2}");
        Console.WriteLine($"Price per large room: ${large_carpet_price:F2}");
        Console.WriteLine($"Cost: ${totalcost:F2}");
        Console.WriteLine($"Tax: ${tax:F2}");
        Console.WriteLine($"Total estimate: ${totalEstimate:F2}");
        Console.WriteLine("This estimate is valid for 30 days");
    }
}