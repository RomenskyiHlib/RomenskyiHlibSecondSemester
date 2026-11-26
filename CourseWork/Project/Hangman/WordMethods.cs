using Hangman.Service;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;

namespace Hangman
{
    class WordMethods
    {
        public static string ChangeUnknownWord(char letter,string word,string unknownWord) 
        {
            char[] unknownChars = unknownWord.ToCharArray();


            for (int i = 0; i < word.Length; i++)
            {
                if (word[i] == letter)
                {
                    int index = i * 2;
                    unknownChars[index] = letter;
                }
            }

            return new string(unknownChars);
        }
    }
}
