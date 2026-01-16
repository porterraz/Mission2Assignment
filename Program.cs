using Mission2Assignment;
using System;
internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Welcome to the dice throwing simulator!");

        Console.WriteLine("How many dice rolls would you like to simulate?");
        string userInput = Console.ReadLine();
        int numRolls = int.Parse(userInput);

        DiceSim ds = new DiceSim();

        int[] results = ds.SimRolls(numRolls);

        Console.WriteLine("\nDICE ROLLING SIMULATION RESULTS");
        Console.WriteLine("Each * represents 1% of the total number of rolls.");
        Console.WriteLine("Total number of rolls = " + numRolls + ".\n");

        for (int i = 2; i <= 12; i++)
        {
            int percentage = (int)Math.Round(((double)results[i] / numRolls) * 100);

            Console.Write(i + ": ");

            for (int j = 0; j < percentage; j++)
            {
                Console.Write("*");
            }

            Console.WriteLine();
        }

        Console.WriteLine("\nThank you for using the dice throwing simulator. Goodbye!");
    }
}