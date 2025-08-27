namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool keepRunning = true;

            while (keepRunning)
            {
                // Input numbers
                Console.Write("Enter the first number: ");
                double num1 = Convert.ToDouble(Console.ReadLine());

                Console.Write("Enter the second number: ");
                double num2 = Convert.ToDouble(Console.ReadLine());

                // Input operator
                Console.Write("Enter an operator (+, -, *, /): ");
                string op = Console.ReadLine();

                double result = 0;
                bool validOperation = true;

                // Processing using if-else
                if (op == "+")
                {
                    result = num1 + num2;
                }
                else if (op == "-")
                {
                    result = num1 - num2;
                }
                else if (op == "*")
                {
                    result = num1 * num2;
                }
                else if (op == "/")
                {
                    if (num2 == 0)
                    {
                        Console.WriteLine("Error: Division by zero is not allowed.");
                        validOperation = false;
                    }
                    else
                    {
                        result = num1 / num2;
                    }
                }
                else
                {
                    Console.WriteLine("Invalid operator entered. Please try again.");
                    validOperation = false;
                }

                // Output
                if (validOperation)
                {
                    Console.WriteLine($"Result: {num1} {op} {num2} = {result}");
                }

                // Ask to continue
                Console.Write("\nDo you want to perform another calculation? (y/n): ");
                string choice = Console.ReadLine().ToLower();

                if (choice != "y")
                {
                    keepRunning = false;
                    Console.WriteLine("Exiting calculator. Goodbye!");
                }
            }
        }
    }
}