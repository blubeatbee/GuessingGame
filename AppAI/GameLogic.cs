using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppAI
{
    // This class handles everything about the game's processes and user inputs.
    internal class GameLogic
    {
        // Fields and properties, some have default values as marked by the '=' sign.
        // "_guessedLetters" will contain a List with every letter the player has guessed.
        // "GameResult" will display whether not player won or lost on a WriteLine after the while loop.
        // "_secretWord" will contain the word player will have to guess upon StartGame().
        private readonly WordBank _wordBank;
        private string _secretWord;
        private List<char> _guessedLetters = new List<char>();
        private int _attemptsLeft = 6;
        public bool IsGameRunning { get; private set; } = false;
        public string GameResult { get; private set; } = string.Empty;
        

        public GameLogic(WordBank wordBank)
        {
            // A null-coalescing operator that throws exception if wordBank is null.
            _wordBank = wordBank ?? throw new ArgumentNullException(nameof(wordBank));
        }

        // When StartGame() is called:
        //      get and sets a random word from the _lexicon List inside WordBank.
        //      clears "_guessedLetters" just in case.
        //      sets "_attempstLeft" to 6. Could be coded such a way that it's set by the player themselves at the start of the game, overriding the default 6 value.
        //      sets "IsGameRunning" to true, ensuring the user may input guesses.
        //      sets "GameResult" as empty, just in case.
        public void StartGame()
        {
            _secretWord = _wordBank.GetRandomWord();
            _guessedLetters.Clear();
            _attemptsLeft = 6;
            IsGameRunning = true;
            GameResult = string.Empty;

            Console.WriteLine($"The Guessing Game has begun!");
            Console.WriteLine($"The secret word has {_secretWord.Length} letters.");
            Console.WriteLine($"You may only guess 1 alphabetical letter at the time.");
            Console.WriteLine($"Attempts remaining: {_attemptsLeft}");
            Console.WriteLine();
            //Console.WriteLine($"Secret Word is {_secretWord}");
            //Console.WriteLine();
        }


        // This method error handles to ensures that the player did not input nothing, or
        // a string greater than 1, or a letter they've already guessed earlier.
        // The letter will be added to "_guessedLetters" List and checked if "_secretWord" contains that letter.
        // 
        // If not, player will lose an attempt and will have to try again.
        //      If attempts reaches 0, the game will end and they will lose.
        // If it does contain that letter, they will not lose an attempt!
        //      If every letter of _secretWord was guessed, then the player wins!
        public void ProcessGuess(string guessInput)
        {
            Console.WriteLine();
            if (!IsGameRunning)
            { 
                return; 
            }
            if (string.IsNullOrWhiteSpace(guessInput)) 
            {
                Console.WriteLine($"Your guess was empty. Please enter a letter.");
                return;
            }
            if (guessInput.Length > 1)
            {
                Console.WriteLine($"You may only guess 1 alphabetical letter at the time. Try again!");
                return;
            }
            char letter = guessInput[0];
            if (_guessedLetters.Contains(letter)) 
            {
                Console.WriteLine("You already guessed that letter. Try again!");
                return;
            }

            _guessedLetters.Add(letter);

            if (_secretWord.Contains(letter))
            {
                Console.WriteLine($"A correct guess!");
                GetWordProgress();
                if (WordIsGuessed())
                {
                    GameResult = $"Congratulations! You guessed the word: {_secretWord}";
                    IsGameRunning = false;
                }
            }
            else
            {
                _attemptsLeft--;
                Console.WriteLine($"Incorrect guess.");
                if (_attemptsLeft > 0)
                {
                    Console.WriteLine($"You have {_attemptsLeft} guesses left.");
                    GetWordProgress();
                }
                else
                {
                    GameResult = $"You ran out of guesses! The secret word was: {_secretWord}";
                    IsGameRunning = false;
                }
            }
        }

        // This method will display every guessed letter, and, if the player has guessed correctly
        // at least once, every correctly guessed letter.
        private void GetWordProgress()
        {
            string lettersGuessed = $"Guessed letters:";
            foreach (char letter in _guessedLetters)
            {
                lettersGuessed += $" {letter}";
            }
            Console.WriteLine(lettersGuessed);

            if (WordContains())
            {
                Console.WriteLine();
                string correctGuesses = $"Secret word contains:";
                foreach (char letter in _guessedLetters)
                {
                    if (_secretWord.Contains(letter))
                    {
                        correctGuesses += $" {letter}";
                    }
                }
                Console.WriteLine(correctGuesses);
            }
            Console.WriteLine();
        }


        // Returns true if any "_guessedLetters" char is contained within "_secretWord".
        // Used to check if the player has correctly guessed at least one letter. 
        private bool WordContains()
        {
            return _guessedLetters.Any(l => _secretWord.Contains(l));
        }

        // Returns true if every char in "_secretWord" can be found inside "_guessedLetters".
        // Used to check if the player has correctly guessed every letter.
        private bool WordIsGuessed()
        {
            return _secretWord.All(l => _guessedLetters.Contains(l));
        }

    }
}
