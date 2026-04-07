using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Enter a number (1-7) for the day of the week:");
        string input = Console.ReadLine();

        // Converting input to an integer
        if (int.TryParse(input, out int day))
        {
            switch (day)
            {
                case 1:
                    Console.WriteLine("Monday: Back to the grind!");
                    break;
                case 2:
                    Console.WriteLine("Tuesday: At least it's not Monday.");
                    break;
                case 3:
                    Console.WriteLine("Wednesday: Hump day!");
                    break;
                case 4:
                    Console.WriteLine("Thursday: Almost there...");
                    break;
                case 5:
                    Console.WriteLine("Friday: Weekend mode activated.");
                    break;
                case 6:
                case 7:
                    // Grouping cases together for the same output
                    Console.WriteLine("It's the weekend! Relax.");
                    break;
                default:
                    // Runs if none of the above cases match
                    Console.WriteLine("Invalid input. Please enter a number between 1 and 7.");
                    break;
            }
        }
        else
        {
            Console.WriteLine("That's not even a number!");
        }
    }
}