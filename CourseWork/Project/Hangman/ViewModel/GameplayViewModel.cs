using Hangman.Model;
using Hangman.Service;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Hangman.ViewModel
{
    public class GameplayViewModel : INotifyPropertyChanged
    {
        private Word? word;

        private string displayWord = string.Empty;
        private string dialogText = "Зіграємо у гру! Вибери правильну літеру.";
        private int mistakesCount = 0;
        private string easterEggSequence = "";
        private bool isEasterEgg = false;
        private bool isProcessing = false;

        public Action? OnWrongLetter { get; set; }
        public Action? OnRoundFinished { get; set; }
        public Action<string>? ShowMessage { get; set; }
        public Action? CloseWithEasterEgg { get; set; }

        public string TargetWord
        {
            get { return word.TargetWord; }
        }

        public string DisplayWord
        {
            get { return displayWord; }
            set
            {
                if (displayWord != value)
                {
                    displayWord = value;
                    OnPropertyChanged(nameof(DisplayWord));
                }
            }
        }

        public string DialogText
        {
            get { return dialogText; }
            set
            {
                if (dialogText != value)
                {
                    dialogText = value;
                    OnPropertyChanged(nameof(DialogText));
                }
            }
        }

        public int MistakesCount
        {
            get { return mistakesCount; }
            set
            {
                if (mistakesCount != value)
                {
                    mistakesCount = value;
                    OnPropertyChanged(nameof(MistakesCount));
                }
            }
        }

        public bool IsEasterEgg
        {
            get { return isEasterEgg; }
        }

        public ICommand GuessLetterCommand { get; }

        public GameplayViewModel()
        {
            GuessLetterCommand = new RelayCommand(HandleGuessLetter, CanGuessLetter);
        }

        public async Task InitializeAsync()
        {
            word = await Word.CreateAsync();
            DisplayWord = word.MaskedWord();
            CommandManager.InvalidateRequerySuggested();
        }

        public async Task DefeatAsync()
        {
            await UpdateStatMethods.DefeatsAsync();
        }

        private bool CanGuessLetter(object? parameter)
        {
            return word != null && isProcessing == false;
        }

        private async void HandleGuessLetter(object? parameter)
        {
            if (parameter == null || word == null)
                return;

            char letter = (char)parameter;
            isProcessing = true;
            CommandManager.InvalidateRequerySuggested();

            easterEggSequence = easterEggSequence + letter;
            if (await CheckEasterEggsAsync())
                return;

            await UpdateStatMethods.FavLetterAsync(letter);

            bool isCorrect = word.CheckLetter(letter);
            DialogText = LinesMethods.Reaction(isCorrect);

            if (isCorrect)
            {
                word.RevealLetter(letter);
                DisplayWord = word.MaskedWord();

                if (word.IsGuessed())
                {
                    await UpdateStatMethods.WinsAsync();
                    OnRoundFinished?.Invoke();
                }
            }
            else
            {
                MistakesCount = MistakesCount + 1;
                OnWrongLetter?.Invoke();

                if (MistakesCount == 6)
                {
                    await UpdateStatMethods.DefeatsAsync();
                    OnRoundFinished?.Invoke();
                }
            }

            isProcessing = false;
            CommandManager.InvalidateRequerySuggested();
        }

        private async Task<bool> CheckEasterEggsAsync()
        {
            if (easterEggSequence.EndsWith("ВИХІД"))
            {
                await UpdateStatMethods.EasterEggExitAsync();
                isEasterEgg = true;
                ShowMessage?.Invoke("Хочете так втекти? Оригінально. За винахідливість цю гру зарахую як перемогу.");
                CloseWithEasterEgg?.Invoke();
                return true;
            }

            if (easterEggSequence.EndsWith("ШИБЕН"))
            {
                await UpdateStatMethods.EasterEggHangmanAsync();
                isEasterEgg = true;
                ShowMessage?.Invoke("ШИБЕНИЦЯ");
                CloseWithEasterEgg?.Invoke();
                return true;
            }

            if (easterEggSequence.EndsWith("ХТОЯ"))
            {
                await UpdateStatMethods.EasterEggWhoIAmAsync();
                isEasterEgg = true;
                Statistics stat = await StatMethods.LoadAsync();
                ShowMessage?.Invoke($"{stat.Nickname}, Перемоги: {stat.Wins}, Поразки: {stat.Defeats}");
                CloseWithEasterEgg?.Invoke();
                return true;
            }

            return false;
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged(string infoAboutProperty)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(infoAboutProperty));
        }
    }
}

