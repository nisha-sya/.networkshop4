using MyApp;
using System;
using Task5;

namespace MyApp
{
    public class Program
    {
        public static void Main()
        {
            // -------------------------------------
            // 1. Ask the user to input a day
            // -------------------------------------
            Console.Write("Enter a day (Example: Sunday): ");
            string dayInput = Console.ReadLine()!.Trim().ToLower();

            // Weekend Logic
            if (dayInput == "friday" || dayInput == "saturday")
            {
                Console.WriteLine("It is: Weekend");
            }
            else
            {
                Console.WriteLine("It is: Weekday");
            }

            Console.WriteLine("\n--- Book Record Task ---");

            // -------------------------------------
            // 2. Create first Book object
            // -------------------------------------
            Book book1 = new Book("C# Fundamentals", "John Doe", 999.99);

            // -------------------------------------
            // 3. Create another object using 'with'
            // -------------------------------------
            Book book2 = book1 with
            {
                Title = "Advanced C# Programming",
                Price = 1500.00
            };

            // -------------------------------------
            // 4. Print first object
            // -------------------------------------
            Console.WriteLine("\nFirst Book:");
            Console.WriteLine($"Title: {book1.Title}, Author: {book1.Author}, Price: {book1.Price}");

            // -------------------------------------
            // 5. Deconstruct second object
            // -------------------------------------
            var (title, author, price) = book2;

            Console.WriteLine("\nSecond Book (After with expression):");
            Console.WriteLine($"Title: {title}");
            Console.WriteLine($"Author: {author}");
            Console.WriteLine($"Price: {price}");
        }
    }
}
