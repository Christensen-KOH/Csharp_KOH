// I keep track of how many times each activity is done during the session and show the summary when the user quits and also in ReflectingActivity, I made sure questions don't repeat until all of them have been used once.

using System;

class Program
{
    static void Main(string[] args)
    {
        int breathingCount = 0;
        int reflectingCount = 0;
        int listingCount = 0;

        string choice = "";

        while (choice != "4")
        {
            Console.Clear();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Start breathing activity");
            Console.WriteLine("  2. Start reflecting activity");
            Console.WriteLine("  3. Start listing activity");
            Console.WriteLine("  4. Quit");
            Console.Write("Select a choice from the menu: ");
            choice = Console.ReadLine();

            if (choice == "1")
            {
                BreathingActivity breathing = new BreathingActivity();
                breathing.Run();
                breathingCount++;
            }
            else if (choice == "2")
            {
                ReflectingActivity reflecting = new ReflectingActivity();
                reflecting.Run();
                reflectingCount++;
            }
            else if (choice == "3")
            {
                ListingActivity listing = new ListingActivity();
                listing.Run();
                listingCount++;
            }
        }

        Console.Clear();
        Console.WriteLine("Session summary:");
        Console.WriteLine($"  Breathing activities completed: {breathingCount}");
        Console.WriteLine($"  Reflecting activities completed: {reflectingCount}");
        Console.WriteLine($"  Listing activities completed: {listingCount}");
        Console.WriteLine("Goodbye!");
    }
}
