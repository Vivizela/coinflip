using System;

namespace coinflip
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("The system will flip a coin. Type heads or tails to play.");

            string coinFlipGuess = Console.ReadLine();

            Random random = new Random();
            int coinResult = random.Next(0, 2);

            if (coinResult == 1 && coinFlipGuess == "heads")
            {
                Console.WriteLine("You win!");
            }


            else if (coinResult == 2 && coinFlipGuess == "tails")
            {
                Console.WriteLine("You win!");
            }

            else
            {
                Console.WriteLine("You lose!");
            }
        }
    }
}
