using System;

namespace MethodAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
            MathOperations2 mathOps = new MathOperations2();

            Console.Write("Enter the first number: ");
            string? input1 = Console.ReadLine();

            // Validate first number
            if (!int.TryParse(input1, out int num1))
            {
                Console.WriteLine("Invalid input for first number. Please enter an integer.");
                return;
            }

            Console.Write("Enter the second number (or press Enter to skip): ");
            string? input2 = Console.ReadLine();

            int result;

            if (string.IsNullOrWhiteSpace(input2))
            {
                // No second number entered — use default
                result = mathOps.AddNumbers(num1);
                Console.WriteLine($"Result (using default second number 10): {result}");
            }
            else
            {
                // Validate second number
                if (!int.TryParse(input2, out int num2))
                {
                    Console.WriteLine("Invalid input for second number. Please enter an integer.");
                    return;
                }

                result = mathOps.AddNumbers(num1, num2);
                Console.WriteLine($"Result: {result}");
            }

            Console.WriteLine("\nTry running again with different inputs!");
        }
    }
}





