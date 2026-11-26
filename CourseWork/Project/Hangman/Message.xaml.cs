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
    /// Interaction logic for MessageBox.xaml
    /// </summary>
    public partial class Message : Window
    {
        public string answer = "";
        public Message(string line, bool YesNoMode)
        {          
            InitializeComponent();      
            Mesg.Text = line;
            
            if (YesNoMode)
                YesNoModeAct();
            
        }

        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void YesNoModeAct()
        {
            Yes.Visibility = Visibility.Visible;
            No.Visibility = Visibility.Visible;
            Ok.Visibility = Visibility.Collapsed;
        }

        private void Yes_Click(object sender, RoutedEventArgs e)
        {
            answer = "Yes";
            this.Close();
        }

        private void No_Click(object sender, RoutedEventArgs e)
        {
            answer = "No";
            this.Close();
        }
    }
}
