using System.Threading.Channels;

namespace AppAI
{
    internal class Program
    {
        // The entry point of the Guessing Game.
        // The StartGame() will set "IsGameRunning" property to true, which puts the 
        // while-statement into a continuous loop until the player guesses correctly or runs
        // out of guess attempts.
        // As long as "IsGameRunning" is true, the player can input a guess into the ProcessGuess() method.
        //      There's currently nothing preventing player from inputting non-alphabet characters such as '-' or '2'.

        // Practically the whole code structure was ouputted by Copilot.
        static void Main(string[] args)
        {
            WordBank wordBank = new WordBank();
            GameLogic game = new GameLogic(wordBank);
            game.StartGame();

            while (game.IsGameRunning)
            {
                Console.Write($"Enter your guess: ");
                string guess = Console.ReadLine().ToLower().Trim();
                game.ProcessGuess(guess);
                Console.WriteLine();
            }
            Console.WriteLine(game.GameResult);
            Console.WriteLine();
            Console.WriteLine($"Press any key to continue...");
            Console.ReadKey();
        }
    }
}