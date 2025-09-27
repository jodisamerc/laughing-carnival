using System;

namespace CarnivalGame
{
    class Program
    {
        static void Main(string[] args)
        {
            Random rand = new Random();
            int numberToGuess = rand.Next(1, 101); // Pick a number between 1 and 100
            int userGuess = 0;
            int attempts = 0;

            Console.WriteLine("Welcome to the Carnival Guessing Game!");
            Console.WriteLine("I've picked a number between 1 and 100. Can you guess what it is?");

            while (userGuess != numberToGuess)
            {
                Console.Write("Enter your guess: ");
                string input = Console.ReadLine();

                if (!int.TryParse(input, out userGuess) || userGuess < 1 || userGuess > 100)
                {
                    Console.WriteLine("Please enter a valid number between 1 and 100.");
                    continue;
                }

                attempts++;

                if (userGuess < numberToGuess)
                {
                    Console.WriteLine("Too low! Try again.");
                }
                else if (userGuess > numberToGuess)
                {
                    Console.WriteLine("Too high! Try again.");
                }
                else
                {
                    Console.WriteLine($"Congratulations! You guessed the number in {attempts} attempts.");
                }
            }
        }
    }
}
