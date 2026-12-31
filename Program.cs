using System;
using System.Globalization;

namespace UnitConverterApplication
{
    internal class Program
    {
        private static void Main()
        {
            Console.Title = "Unit Converter Application";
            bool continueRunning = true;

            while (continueRunning)
            {
                Console.Clear();
                Console.WriteLine("====================================");
                Console.WriteLine("       UNIT CONVERTER APPLICATION");
                Console.WriteLine("====================================");
                Console.WriteLine("1. Length conversion");
                Console.WriteLine("2. Weight conversion");
                Console.WriteLine("3. Distance conversion (km and miles)");
                Console.WriteLine("4. Exit");
                Console.Write("\nChoose an option: ");

                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ConvertLength();
                        break;
                    case "2":
                        ConvertWeight();
                        break;
                    case "3":
                        ConvertDistance();
                        break;
                    case "4":
                        continueRunning = false;
                        Console.WriteLine("\nThank you for using the Unit Converter.");
                        break;
                    default:
                        Console.WriteLine("\nInvalid menu choice. Please select 1 to 4.");
                        Pause();
                        break;
                }
            }
        }

        private static void ConvertLength()
        {
            Console.Clear();
            Console.WriteLine("--- LENGTH CONVERSION ---");
            Console.WriteLine("1. Metre to centimetre");
            Console.WriteLine("2. Centimetre to metre");
            Console.WriteLine("3. Metre to kilometre");
            Console.WriteLine("4. Kilometre to metre");
            Console.Write("Choose conversion: ");

            string? choice = Console.ReadLine();
            double factor;
            string fromUnit;
            string toUnit;

            switch (choice)
            {
                case "1": factor = 100; fromUnit = "metres"; toUnit = "centimetres"; break;
                case "2": factor = 0.01; fromUnit = "centimetres"; toUnit = "metres"; break;
                case "3": factor = 0.001; fromUnit = "metres"; toUnit = "kilometres"; break;
                case "4": factor = 1000; fromUnit = "kilometres"; toUnit = "metres"; break;
                default:
                    Console.WriteLine("Invalid conversion option.");
                    Pause();
                    return;
            }

            if (TryReadNonNegativeValue($"Enter value in {fromUnit}: ", out double value))
            {
                double result = value * factor;
                Console.WriteLine($"Result: {value:0.####} {fromUnit} = {result:0.####} {toUnit}");
            }
            Pause();
        }

        private static void ConvertWeight()
        {
            Console.Clear();
            Console.WriteLine("--- WEIGHT CONVERSION ---");
            Console.WriteLine("1. Kilogram to gram");
            Console.WriteLine("2. Gram to kilogram");
            Console.WriteLine("3. Kilogram to pound");
            Console.WriteLine("4. Pound to kilogram");
            Console.Write("Choose conversion: ");

            string? choice = Console.ReadLine();
            double factor;
            string fromUnit;
            string toUnit;

            switch (choice)
            {
                case "1": factor = 1000; fromUnit = "kilograms"; toUnit = "grams"; break;
                case "2": factor = 0.001; fromUnit = "grams"; toUnit = "kilograms"; break;
                case "3": factor = 2.20462262; fromUnit = "kilograms"; toUnit = "pounds"; break;
                case "4": factor = 1 / 2.20462262; fromUnit = "pounds"; toUnit = "kilograms"; break;
                default:
                    Console.WriteLine("Invalid conversion option.");
                    Pause();
                    return;
            }

            if (TryReadNonNegativeValue($"Enter value in {fromUnit}: ", out double value))
            {
                double result = value * factor;
                Console.WriteLine($"Result: {value:0.####} {fromUnit} = {result:0.####} {toUnit}");
            }
            Pause();
        }

        private static void ConvertDistance()
        {
            Console.Clear();
            Console.WriteLine("--- DISTANCE CONVERSION ---");
            Console.WriteLine("1. Kilometre to mile");
            Console.WriteLine("2. Mile to kilometre");
            Console.Write("Choose conversion: ");

            string? choice = Console.ReadLine();
            double factor;
            string fromUnit;
            string toUnit;

            switch (choice)
            {
                case "1": factor = 0.621371; fromUnit = "kilometres"; toUnit = "miles"; break;
                case "2": factor = 1.609344; fromUnit = "miles"; toUnit = "kilometres"; break;
                default:
                    Console.WriteLine("Invalid conversion option.");
                    Pause();
                    return;
            }

            if (TryReadNonNegativeValue($"Enter value in {fromUnit}: ", out double value))
            {
                double result = value * factor;
                Console.WriteLine($"Result: {value:0.####} {fromUnit} = {result:0.####} {toUnit}");
            }
            Pause();
        }

        private static bool TryReadNonNegativeValue(string message, out double value)
        {
            Console.Write(message);
            string? input = Console.ReadLine();

            bool valid = double.TryParse(
                input,
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out value
            );

            if (!valid || double.IsNaN(value) || double.IsInfinity(value) || value < 0)
            {
                Console.WriteLine("Invalid input. Enter a valid non-negative number (example: 12.5).");
                return false;
            }

            return true;
        }

        private static void Pause()
        {
            Console.WriteLine("\nPress Enter to return to the main menu...");
            Console.ReadLine();
        }
    }
}
