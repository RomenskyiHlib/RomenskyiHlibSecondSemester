using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Hangman.Model
{
    public class Word
    {
        private static readonly Random random = new Random();
        public string TargetWord { get; }
        private List<char> guessedLetters = new List<char>();
        private Word(string targetWord)
        {
            TargetWord = targetWord.ToUpper();
        }

        public static async Task<Word> CreateAsync()
        {
            using FileStream stream = new FileStream("Words.json", FileMode.Open);
            List<string> words = await JsonSerializer.DeserializeAsync<List<string>>(stream) ?? new List<string>();
            int index = random.Next(words.Count);
            return new Word(words[index]);
        }

        public bool CheckLetter(char letter)
        {
            if (TargetWord.Contains(letter)) 
                return true;
            else return false;
        }

        public void RevealLetter(char letter)
        {
            if (!guessedLetters.Contains(letter))
                guessedLetters.Add(letter);
        }

        public string MaskedWord()
        {
            List<string> parts = new List<string>();

            for (int i = 0; i < TargetWord.Length; i++)
            {
                char character = TargetWord[i];
                if (guessedLetters.Contains(character))
                    parts.Add(character.ToString());
                else
                    parts.Add("_");
            }

            return string.Join(" ", parts);
        }

        public bool IsGuessed()
        {
            for (int i = 0; i < TargetWord.Length; i++)
            {
                if (!guessedLetters.Contains(TargetWord[i]))
                    return false;
            }
            return true;
        }

        public bool WordValidation()
        {
            if(string.IsNullOrWhiteSpace(TargetWord)) 
                return false;
            if (TargetWord.Length >= 8 || TargetWord.Length < 3)
                return false;
            foreach (char character in TargetWord)
            {
                if (!"АБВГҐДЕЄЖЗИІЇЙКЛМНОПРСТУФХЦЧШЩЬЮЯ".Contains(character))
                return false;
            }
            
            return true;
        }
    }
}

