using Hangman.Model;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace Hangman.Service
{
    public class UpdateStatMethods
    {
        private static StatMethods statMethods = new StatMethods();
        private Statistics stat = statMethods.Load();

        public void Wins()
        {
            stat.Wins += 1;
            statMethods.Save(stat);
        }

        public void Defeats()
        {
            stat.Defeats += 1;
            statMethods.Save(stat);
        }

        public void FavLetter(char letter)
        { 
            stat.Letters ??= new Dictionary<char, int>();
            if (!stat.Letters.ContainsKey(letter))
                stat.Letters[letter] = 1;
            else
                stat.Letters[letter]++;

            statMethods.Save(stat);
        }
        public void EasterEggWhoIAm()
        {
            if (!stat.WhoIAmEE)
            {
                stat.WhoIAmEE = true;
                statMethods.Save(stat);
            }
        }
        public void EasterEggExit()
        {
            if (!stat.ExitEE)
            {
                Wins();
                stat.ExitEE = true;
                statMethods.Save(stat);
            }
        }
        public void EasterEggHangman()
        {
            if (!stat.HangmanEE)
            {
                stat.HangmanEE = true;
                statMethods.Save(stat);
            }
        }
    }
}
