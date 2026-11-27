using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Hangman
{
    internal static class ButtonCreate
    {
        public static Button BCreate(int i, int j, int y,string alphabet)
        {
            Button letter = new Button();
            letter.Name = alphabet[y].ToString();
            letter.Content = alphabet[y].ToString();
            letter.Width = 35;
            letter.Height = 35;
            letter.FontSize = 33;        
            Grid.SetRow(letter, j);
            Grid.SetColumn(letter, i);
            letter.FontFamily = new FontFamily(new Uri("pack://application:,,,/"), "./FontFamily/#Comic Jens Free Pro");            
            return letter;
        } 
    }
}
