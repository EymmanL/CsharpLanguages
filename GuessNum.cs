using System;

class GuessNum
{
    static void Main()
    {
        Random random = new Random();
        int secretNumber = random.Next(1, 101);
        int guesses = 0;

        Console.WriteLine("I'm thinking of a number from 1 to 100!");

        while (true)
        {
            Console.Write("Your guess: ");
            string? input = Console.ReadLine();

            if (!int.TryParse(input, out int guess))
            {
                Console.WriteLine("Please enter a valid number.");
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
    }
}