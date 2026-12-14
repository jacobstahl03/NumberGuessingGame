using System;

namespace NumberGuessingGame
{
    class Program
    {
        static void Main(string[] args)
        {
            
            Console.WriteLine("Guess a number between 1 and 100:");
            
            int guess;
            int attempts = 0;
            int secretNumber = GenerateRandomNumber();
            do
            {
                guess = GetGuess();
                attempts++;
                CheckGuess(secretNumber, guess, attempts);

            } while (guess != secretNumber);
        }
        static int GenerateRandomNumber()
        {
            Random secretNumber = new Random();
            int secret =  secretNumber.Next(1, 101);
            return secret;
        }

        static int GetGuess()
        {
            bool validNumber = int.TryParse(Console.ReadLine(), out int number);
            if (validNumber == false)
            {
                Console.WriteLine("Please enter a valid number!");
                return GetGuess();
            }
            else
            {
                return number;
            }
            
        }
        static void CheckGuess(int secretNumber, int guess, int attempts)
        {
            if (guess > secretNumber)
            {
                Console.WriteLine("Guess Lower!");
                
            }
            else if (guess < secretNumber)
            {
                Console.WriteLine("Guess Higher!");
            }
            else
            {
                Console.WriteLine($"The number was {secretNumber}! It took you {attempts} attempts!");
            }
        }
    }
}
