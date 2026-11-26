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
        private Word word;
        private UpdateStatMethods updateStatMethods;
        private StatMethods statMethods;

        private string displayWord = string.Empty;
        private string dialogText = "Зіграємо у гру! Вибери правильну літеру.";
        private int mistakesCount = 0;
        private string easterEggSequence = "";
        private bool isEasterEgg = false;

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

        public GameplayViewModel(UpdateStatMethods UpdateStatMethods, StatMethods StatMethods)
        {
            updateStatMethods = UpdateStatMethods;
            statMethods = StatMethods;
            word = new Word();

            DisplayWord = word.MaskedWord();
            GuessLetterCommand = new RelayCommand(HandleGuessLetter);
        }

        private void HandleGuessLetter(object? parameter)
        {
            if (parameter == null)
                return;

            char letter = (char)parameter;

            easterEggSequence = easterEggSequence + letter;
            if (CheckEasterEggs())
            {
                return;
            }

            updateStatMethods.FavLetter(letter);

            bool isCorrect = word.CheckLetter(letter);
            DialogText = LinesMethods.Reaction(isCorrect);

            if (isCorrect)
            {
                word.RevealLetter(letter);
                DisplayWord = word.MaskedWord();

                if (word.IsGuessed())
                {
                    updateStatMethods.Wins();
                    OnRoundFinished?.Invoke();
                }
            }
            else
            {
                MistakesCount = MistakesCount + 1;
                OnWrongLetter?.Invoke();

                if (MistakesCount == 6)
                {
                    updateStatMethods.Defeats();
                    OnRoundFinished?.Invoke();
                }
            }
        }

        private bool CheckEasterEggs()
        {
            if (easterEggSequence.EndsWith("ВИХІД"))
            {
                updateStatMethods.EasterEggExit();
                isEasterEgg = true;
                ShowMessage?.Invoke("Хочете так втекти? Оригінально. За винахідливість цю гру зарахую як перемогу.");
                CloseWithEasterEgg?.Invoke();
                return true;
            }

            if (easterEggSequence.EndsWith("ШИБЕН"))
            {
                updateStatMethods.EasterEggHangman();
                isEasterEgg = true;
                ShowMessage?.Invoke("ШИБЕНИЦЯ");
                CloseWithEasterEgg?.Invoke();
                return true;
            }

            if (easterEggSequence.EndsWith("ХТОЯ"))
            {
                updateStatMethods.EasterEggWhoIAm();
                isEasterEgg = true;
                Statistics stat = statMethods.Load();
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

