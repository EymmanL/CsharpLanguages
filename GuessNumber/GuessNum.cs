using System;

class GuessNum
{
    static void Main()
    {
        while (true)
        {
            Random random = new Random();
            int secretNumber = random.Next(1, 101);
            int guesses = 0;

            Console.WriteLine("\nI'm thinking of a number from 1 to 100!");

            while (true)
            {
                Console.Write("Your guess: ");
                string? input = Console.ReadLine();

                if (!int.TryParse(input, out int guess))
                {
                    Console.WriteLine("Please enter a valid number.");
                    continue;
                }

                if (guess < 1 || guess > 100)
                {
                    Console.WriteLine("Please enter a number between 1 and 100.");
                    continue;
                }

                guesses++;

                if (guess < secretNumber)
                {
                    Console.WriteLine("Too low! Try again.");
                }
                else if (guess > secretNumber)
                {
                    Console.WriteLine("Too high! Try again.");
                }
                else
                {
                    Console.WriteLine($"You got it in {guesses} guesses!");
                    break;
                }
            }

            Console.Write("Play again? (y/n): ");
            string? answer = Console.ReadLine();

            if (!string.Equals(answer, "y", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Thanks for playing!");
                break;
            }
        }
    }
}