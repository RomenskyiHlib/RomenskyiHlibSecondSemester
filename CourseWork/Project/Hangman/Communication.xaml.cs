using Hangman.Model;
using Hangman.Service;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace Hangman
{
    /// <summary>
    /// Interaction logic for Communication.xaml
    /// </summary>
    public partial class Communication : Window
    {
        private DispatcherTimer visibilityTimer;
        private AnimationMethods animationMethods = new AnimationMethods();
        private Statistics stat = new Statistics();
        private List<string> lines = new List<string>();
        private int i = 0;
        public Communication()
        {   
            InitializeComponent();
            animationMethods.HangmanAnimation(2, 1, "textBoxAnimation/TextBox");
            animationMethods.SetupTimer(500, TextBox);
            FadeInOutMethods.FadeOut(FadeOverlay, 1.3, HideFadeOverlay);
            TimerForVisibility();
        }
        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            stat = await StatMethods.LoadAsync();
            using FileStream stream = new FileStream("Phrases.json", FileMode.Open);
            lines = await JsonSerializer.DeserializeAsync<List<string>>(stream) ?? new List<string>();
            NextLine();
        }

        private void HideFadeOverlay()
        {
            FadeOverlay.Visibility = Visibility.Collapsed;
        }
        public void NextLine()
        {
            if (i >= lines.Count)
            {
                LinesEnd();
                return;
            }

            if (i >= 0 && i < lines.Count)
            {
                if (i == 1)
                {
                    Lines.Text = $"{lines[i]}{stat.Nickname}!";
                }
                else
                {
                    Lines.Text = lines[i];
                }
            }
        }

        private void Next_Click(object sender, RoutedEventArgs e)
        {
            i += 1;
            NextLine();         
        }

        private void LinesEnd()
        {
            Next.Visibility = Visibility.Collapsed;
            Lines.Visibility = Visibility.Collapsed;
            TextBox.Visibility = Visibility.Collapsed;
            Black.Visibility = Visibility.Visible;
            Next2.Visibility = Visibility.Visible;
            Guide.Visibility = Visibility.Visible;
        }

        private void TimerForVisibility()
        {
            visibilityTimer = new DispatcherTimer();
            visibilityTimer.Interval = TimeSpan.FromSeconds(4);
            visibilityTimer.Tick += VisibilityTimer_Tick;
            visibilityTimer.Start();
        }
        private void VisibilityTimer_Tick(object sender, EventArgs e)
        {
            visibilityTimer.Stop();
            visibilityTimer.Tick -= VisibilityTimer_Tick;

            Next.Visibility = Visibility.Visible;
            TextBox.Visibility = Visibility.Visible;
            Lines.Visibility = Visibility.Visible;
            
        }

        private void Next2_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }


        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            Gameplay gameplay = new Gameplay();
            gameplay.Show();
        }
    }
}
