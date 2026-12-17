class Calculator
{
    public static void Main()
    {
        var calculator = new Calculator();
        calculator.Run();
    }

    private Calculator()
    {
    }

    private void Run()
    {
        bool isRunning = true;

        while (isRunning)
        {
            Console.WriteLine();
            Console.WriteLine("╔════════════════════════════════════════════╗");
            Console.WriteLine("║       Modern Calculator Application        ║");
            Console.WriteLine("╠════════════════════════════════════════════╣");
            Console.WriteLine("║  1. Add (+)                                ║");
            Console.WriteLine("║  2. Subtract (-)                           ║");
            Console.WriteLine("║  3. Multiply (*)                           ║");
            Console.WriteLine("║  4. Divide (/)                             ║");
            Console.WriteLine("║  5. Exit                                   ║");
            Console.WriteLine("╚════════════════════════════════════════════╝");
            Console.Write("Enter your choice: ");

            string? input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Invalid input. Please try again.");
                continue;
            }

            if (!int.TryParse(input, out int choice))
            {
                Console.WriteLine("Invalid choice. Please enter a number between 1 and 5.");
                continue;
            }

            if (choice == 5)
            {
                Console.WriteLine("Calculator exiting. Goodbye!");
                break;
            }

            Console.Write("Enter the first number: ");
            string? num1Input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(num1Input))
            {
                Console.WriteLine("Invalid input. Please try again.");
                continue;
            }

            Console.Write("Enter the second number: ");
            string? num2Input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(num2Input))
            {
                Console.WriteLine("Invalid input. Please try again.");
                continue;
            }

            double? result = Calculate(choice, num1Input, num2Input);
            if (result.HasValue)
            {
                Console.WriteLine($"Result: {result.Value:F2}");
            }
        }
    }

    private double? Calculate(int choice, string? num1Input, string? num2Input)
    {
        if (!double.TryParse(num1Input, out double num1) ||
            !double.TryParse(num2Input, out double num2))
        {
            Console.WriteLine("Invalid number format. Please enter valid numbers.");
            return null;
        }

        switch (choice)
        {
            case 1:
                Console.WriteLine($"Result: {num1 + num2:F2}");
                return num1 + num2;

            case 2:
                Console.WriteLine($"Result: {num1 - num2:F2}");
                return num1 - num2;

            case 3:
                Console.WriteLine($"Result: {num1 * num2:F2}");
                return num1 * num2;

            case 4:
                if (num2 == 0)
                {
                    Console.WriteLine("Error: Cannot divide by zero!");
                    return null;
                }
                Console.WriteLine($"Result: {num1 / num2:F2}");
                return num1 / num2;

            default:
                Console.WriteLine("Invalid choice.");
                return null;
        }
    }
}