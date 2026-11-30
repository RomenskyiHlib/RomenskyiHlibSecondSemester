using Hangman.Model;
using Hangman.Service;
using Hangman.ViewModel;
using System.Diagnostics.Metrics;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace Hangman
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class Gameplay : Window
    {
        private GameplayViewModel viewModel;
        private AnimationMethods animationMethods = new AnimationMethods();

        private DispatcherTimer? closeWindowTimer;
        private int frameCount = 8;
        private int currentFrame = 1;
        private bool isRoundFinished = false;
        private bool isDefeatSaved = false;
        public Gameplay()
        {
            InitializeComponent();
            viewModel = new GameplayViewModel();
            viewModel.OnWrongLetter = HandleWrongLetterAnimation;
            viewModel.OnRoundFinished = StartFinishTimer;
            viewModel.ShowMessage = ShowInfoMessage;
            viewModel.CloseWithEasterEgg = CloseWindow;

            DataContext = viewModel;

            CreateAlphabetButtons();

            animationMethods.HangmanAnimation(frameCount, currentFrame, "hangmanAnimation/Hangman");
            animationMethods.SetupTimerOneRound(110, Hangman);

        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            await viewModel.InitializeAsync();
        }

        private void CreateAlphabetButtons()
        {
            string alphabet = "АБВГҐДЕЄЖЗИІЇЙКЛМНОПРСТУФХЦЧШЩЬЮЯ";
            int index = 0;

            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < alphabet.Length / 4 + 1; j++)
                {
                    Button letter = ButtonCreate.BCreate(j, i, index, alphabet);
                    letter.Command = viewModel.GuessLetterCommand;
                    letter.CommandParameter = alphabet[index];
                    letter.Click += Letter_Click;
                    letter.Style = (Style)TryFindResource("MainButtonStyle");
                    Letters.Children.Add(letter);

                    index = index + 1;
                    if (index >= alphabet.Length)
                    {
                        break;
                    }
                }
            }
        }

        private void Letter_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button)
            {
                button.Visibility = Visibility.Collapsed;
            }
        }

        private void HandleWrongLetterAnimation()
        {
            (int newFrame, int newCount) = animationMethods.TimerStop(frameCount, currentFrame);
            currentFrame = newFrame;
            frameCount = newCount;

            animationMethods.HangmanAnimation(frameCount, currentFrame, "hangmanAnimation/Hangman");
            animationMethods.SetupTimerOneRound(110, Hangman);
        }

        private void StartFinishTimer()
        {
            isRoundFinished = true;

            closeWindowTimer = new DispatcherTimer();
            closeWindowTimer.Interval = TimeSpan.FromSeconds(1);
            closeWindowTimer.Tick += CloseWindowTimer_Tick;
            closeWindowTimer.Start();
        }

        private void CloseWindowTimer_Tick(object? sender, EventArgs e)
        {
            if (closeWindowTimer != null)
            {
                closeWindowTimer.Stop();
                closeWindowTimer.Tick -= CloseWindowTimer_Tick;
            }

            Close();
        }

        private void ShowInfoMessage(string message)
        {
            Message msgBox = new Message(message,false);
            msgBox.ShowDialog();
        }

        private void CloseWindow()
        {
            Close();
        }

        private async void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (viewModel.IsEasterEggEqualWord)
            {
                Gameplay window = new Gameplay();
                window.Show();
                return;
            }

            if (isDefeatSaved)
                return;

            if (viewModel.IsEasterEgg)
            {
                Menu menu = new Menu();
                menu.Show();
                return;
            }

            if (isRoundFinished == false)
            {
                Message msgBox = new Message("Ви дійсно хочете вийти? (Цю гру буде зараховано як поразку, якщо що)", true);
                msgBox.ShowDialog();
                if (msgBox.answer == "No")
                {
                    e.Cancel = true;
                    return;
                }

                e.Cancel = true;
                await viewModel.DefeatAsync();
                isDefeatSaved = true;
                Menu menu = new Menu();
                menu.Show();
                Close();
            }
            else
            {
                GameplayResult window = new GameplayResult(viewModel.TargetWord, viewModel.MistakesCount);
                window.Show();
            }
        }
    }
}
