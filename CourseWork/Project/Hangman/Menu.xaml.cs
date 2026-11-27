using Hangman.Model;
using Hangman.Service;
using Hangman.ViewModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;
using System.Xml.Linq;

namespace Hangman
{
    /// <summary>
    /// Interaction logic for Menu.xaml
    /// </summary>
    public partial class Menu : Window
    {
        private readonly MenuViewModel viewModel;
        private readonly AnimationMethods animationMethods = new AnimationMethods();

        private bool isClosingAnimated;
        private bool nextFrame;
        private bool isClosingInProgress;

        public Menu()
        {
            InitializeComponent();

            viewModel = new MenuViewModel();
            viewModel.ShowMessage = ShowInfoMessage;
            viewModel.AskConfirm = ShowYesNoMessage;
            viewModel.RequestStartGame = StartGameRequested;
            viewModel.RequestClose = CloseWindowRequested;

            DataContext = viewModel;

            animationMethods.HangmanAnimation(26, 1, "hangmanAnimation/Hangman");
            animationMethods.SetupTimer(90, Hangman);
            FadeInOutMethods.FadeOut(FadeOverlay, 0.9, HideFadeOverlay);
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            await viewModel.InitializeState();
        }

        private void ShowInfoMessage(string message)
        {
            Message msgBox = new Message(message, false);
            msgBox.ShowDialog();
        }

        private bool ShowYesNoMessage(string question)
        {
            Message msgBox = new Message(question, true);
            msgBox.ShowDialog();
            return msgBox.answer == "Yes";
        }

        private void StartGameRequested()
        {
            nextFrame = true;
            Close();
        }

        private void CloseWindowRequested()
        {
            Close();
        }

        private void HideFadeOverlay()
        {
            FadeOverlay.Visibility = Visibility.Collapsed;
        }
        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (isClosingAnimated)
                return;

            e.Cancel = true;

            if (isClosingInProgress)
                return;

            isClosingInProgress = true;

            FadeOverlay.Visibility = Visibility.Visible;
            FadeInOutMethods.FadeIn(FadeOverlay, 0.5);

            var closeTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(0.5)
            };
            closeTimer.Tick += CloseTimer_Tick;
            closeTimer.Start();
        }

        private void CloseTimer_Tick(object? sender, EventArgs e)
        {
            if (sender is DispatcherTimer timer)
            {
                timer.Stop();
                timer.Tick -= CloseTimer_Tick;
            }

            isClosingAnimated = true;
            isClosingInProgress = false;

            if (nextFrame)
            {
                var stat = viewModel.Stat;
                Window nextWindow = (stat.Wins == 0 && stat.Defeats == 0) ? new Communication(): new Gameplay();

                nextWindow.Show();
            }

            Close();
        }
    }
}

