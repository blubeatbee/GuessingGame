using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppAI
{
    // Class contains a predefined, hard coded list with words.
    // A single word will be randomly chosen which will be used in the guessing game. 
    // The user will not privy to this List. 
    // However, if a player plays more than 100 times, they're guaranteed to get repeated words.
    // An alternate way to solve this could've been to access an external file which contains a larger set of words instead.
    internal class WordBank
    {
        private readonly List<string> _lexicon = new List<string> {
            "apple", "banana", "orange", "grape", "melon", "kiwi", "mango", "peach", "pear", "plum",
            "chair", "table", "couch", "bed", "desk", "lamp", "shelf", "door", "window", "floor",
            "car", "truck", "bike", "train", "plane", "boat", "scooter", "bus", "van", "taxi",
            "dog", "cat", "bird", "fish", "horse", "cow", "pig", "sheep", "goat", "chicken",
            "sun", "moon", "star", "cloud", "rain", "snow", "wind", "fire", "water", "earth",
            "book", "pen", "paper", "pencil", "ruler", "eraser", "folder", "stapler", "tape", "glue",
            "computer", "phone", "tablet", "laptop", "screen", "keyboard", "mouse", "printer", "speaker", "camera",
            "shirt", "pants", "shoes", "socks", "hat", "coat", "dress", "skirt", "gloves", "scarf",
            "ball", "doll", "game", "puzzle", "toy", "block", "card", "dice", "robot", "teddy",
            "tree", "flower", "grass", "leaf", "root", "branch", "forest", "garden", "plant", "seed"
        };

        private readonly Random _rngesus = new Random();
        public string GetRandomWord()
        {
            int index = _rngesus.Next(_lexicon.Count);
            return _lexicon[index];
        }
    }
}
