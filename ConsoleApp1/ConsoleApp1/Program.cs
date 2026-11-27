using System;

namespace Assignment02
{
    internal class Program
    {
        const string MaterialName = "Iron";
        const double SmeltRate = 0.2500;
        const double SalvageRate = 0.3000;
        const double MaxBatch = 500.0;

        static void Main(string[] args)
        {
            Console.WriteLine("-----------------------------------");
            Console.WriteLine("--     Welcome to the Forge      --");
            Console.WriteLine("-----------------------------------");
            Console.WriteLine($"=> {MaterialName} Smelting {SmeltRate} / Salvage {SalvageRate}");
            Console.WriteLine("=> Key 'S' for Smelt (Ore -> Ingot)");
            Console.WriteLine("=> Key 'B' for Breakdown (Ingot -> Ore)");
            Console.Write("=> Choose Menu: ");
            string menuInput = Console.ReadLine() ?? string.Empty;
            bool isMenuParsed = char.TryParse(menuInput.Trim(), out char selectedMenu);

            Console.Write("=> How much would you like: ");
            string amountInput = Console.ReadLine() ?? string.Empty;
            bool isAmountParsed = double.TryParse(amountInput.Trim(), out double batchAmount);

            if (isAmountParsed && batchAmount > 0 && batchAmount <= MaxBatch)
            {
                if (isMenuParsed && (selectedMenu == 'S' || selectedMenu == 's'))
                {
                    double resultingIngot = batchAmount * SmeltRate;
                    Console.WriteLine($"=> {batchAmount:F2} {MaterialName} Ore = {resultingIngot:F2} {MaterialName} Ingot");
                }
                else if (isMenuParsed && (selectedMenu == 'B' || selectedMenu == 'b'))
                {
                    double resultingOre = batchAmount / SalvageRate;
                    Console.WriteLine($"=> {batchAmount:F2} {MaterialName} Ingot = {resultingOre:F2} {MaterialName} Ore");
                }
                else
                {
                    Console.WriteLine("Error: Invalid menu selection. Please choose 'S' or 'B'.");
                }
            }
            else
            {
                Console.WriteLine($"Error: Invalid amount. Enter a number greater than 0 and up to {MaxBatch:F2}.");
            }
        }
    }
}