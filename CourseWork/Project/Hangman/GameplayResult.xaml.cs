using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Hangman
{
    /// <summary>
    /// Interaction logic for GameplayResult.xaml
    /// </summary>
    public partial class GameplayResult : Window
    {
        public GameplayResult(string word,int mistakeCount)
        {           
            InitializeComponent();
            if (mistakeCount == 6)
                IfGameOver();
            else IfWin();
            Word.Text = word;
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {          
            this.Close();
        }

        private void IfGameOver()
        {
            Result.Source = new BitmapImage(new Uri("pack://application:,,,/Images/GameOver.png", UriKind.Absolute));
            Bg.Source = new BitmapImage(new Uri("pack://application:,,,/Images/Bg GO.png", UriKind.Absolute));
        }
        private void IfWin()
        {
            Result.Source = new BitmapImage(new Uri("pack://application:,,,/Images/Win.png", UriKind.Absolute));
            Bg.Source = new BitmapImage(new Uri("pack://application:,,,/Images/Bg Win.png", UriKind.Absolute));
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            Menu menu = new Menu();
            menu.Show();
        }
    }
    
}
