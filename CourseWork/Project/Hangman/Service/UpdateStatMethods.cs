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
    public static class UpdateStatMethods
    {
        public static async Task WinsAsync()
        {
            Statistics stat = await StatMethods.LoadAsync();
            stat.Wins += 1;
            await StatMethods.SaveAsync(stat);
        }

        public static async Task DefeatsAsync()
        {
            Statistics stat = await StatMethods.LoadAsync();
            stat.Defeats += 1;
            await StatMethods.SaveAsync(stat);
        }

        public static async Task FavLetterAsync(char letter)
        {
            Statistics stat = await StatMethods.LoadAsync();
            stat.Letters ??= new Dictionary<char, int>();
            if (!stat.Letters.ContainsKey(letter))
                stat.Letters[letter] = 1;
            else
                stat.Letters[letter]++;

            await StatMethods.SaveAsync(stat);
        }
        public static async Task EasterEggWhoIAmAsync()
        {
            Statistics stat = await StatMethods.LoadAsync();
            if (!stat.WhoIAmEE)
            {
                stat.WhoIAmEE = true;
                await StatMethods.SaveAsync(stat);
            }
        }
        public static async Task EasterEggExitAsync()
        {
            Statistics stat = await StatMethods.LoadAsync();
            if (!stat.ExitEE)
            {
                stat.Wins += 1;
                stat.ExitEE = true;
                await StatMethods.SaveAsync(stat);
            }
        }
        public static async Task EasterEggHangmanAsync()
        {
            Statistics stat = await StatMethods.LoadAsync();
            if (!stat.HangmanEE)
            {
                stat.HangmanEE = true;
                await StatMethods.SaveAsync(stat);
            }
        }
    }
}
