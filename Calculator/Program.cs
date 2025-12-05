using System;

namespace Calculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double num1 = 0.00;
            double num2 = 0.00;

            try
            {
                Console.Write("Enter the first operand: ");
                num1 = Convert.ToDouble(Console.ReadLine());

                Console.Write("Enter the second operand: ");
                num2 = Convert.ToDouble(Console.ReadLine());
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"\nError: {ex.Message}");
                return;
            }

            Console.Write("Choose an operator (+, -, *, /): ");
            string op = Console.ReadLine();

            double result = 0.00;

            switch (op)
            {
                case "+":
                    result = num1 + num2;
                    break;
                case "-":
                    result = num1 + num2;
                    break;
                case "*":
                    result = num1 + num2;
                    break;
                case "/":
                    result = num1 + num2;
                    break;
                default:
                    Console.WriteLine("\nInvalid operator, please try again.");
                    return;
            }

            Console.WriteLine($"\n{num1} {op} {num2} = {result}");
        }
    }
}
