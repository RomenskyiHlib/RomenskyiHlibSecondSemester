using Hangman.Model;
using Hangman.Service;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Hangman.ViewModel
{
    public class MenuViewModel : INotifyPropertyChanged
    {
        private Statistics stat = new Statistics();
        private string userNameInput;
        private bool isMenuButtonsVisible;
        private bool isBlackVisible;
        private bool isNicknameBoxVisible;
        private bool isStatVisible;

        public Action<string>? ShowMessage { get; set; }
        public Func<string, bool>? AskConfirm { get; set; }
        public Action? RequestStartGame { get; set; }
        public Action? RequestClose { get; set; }

        public Statistics Stat
        {
            get { return stat; }
            set
            {
                if (stat != value)
                {
                    stat = value;
                    OnPropertyChanged(nameof(Stat));
                }
            }
        }

        public string UserNameInput
        {
            get { return userNameInput; }
            set
            {
                if (userNameInput != value)
                {
                    userNameInput = value;
                    OnPropertyChanged(nameof(UserNameInput));
                }
            }
        }

        public bool IsMenuButtonsVisible
        {
            get { return isMenuButtonsVisible; }
            set
            {
                if (isMenuButtonsVisible != value)
                {
                    isMenuButtonsVisible = value;
                    OnPropertyChanged(nameof(IsMenuButtonsVisible));
                }
            }
        }

        public bool IsBlackVisible
        {
            get { return isBlackVisible; }
            set
            {
                if (isBlackVisible != value)
                {
                    isBlackVisible = value;
                    OnPropertyChanged(nameof(IsBlackVisible));
                }
            }
        }

        public bool IsNicknameBoxVisible
        {
            get { return isNicknameBoxVisible; }
            set
            {
                if (isNicknameBoxVisible != value)
                {
                    isNicknameBoxVisible = value;
                    OnPropertyChanged(nameof(IsNicknameBoxVisible));
                }
            }
        }

        public bool IsStatsVisible
        {
            get { return isStatVisible; }
            set
            {
                if (isStatVisible != value)
                {
                    isStatVisible = value;
                    OnPropertyChanged(nameof(IsStatsVisible));
                }
            }
        }

        public ICommand StartGameCommand { get; }
        public ICommand StatisticsCommand { get; }
        public ICommand HideStatisticsCommand { get; }
        public ICommand ConfirmNicknameCommand { get; }
        public ICommand EraseDataCommand { get; }
        public ICommand QuitCommand { get; }

        public MenuViewModel()
        {
            StartGameCommand = new RelayCommand(_ => RequestStartGame?.Invoke());
            StatisticsCommand = new RelayCommand(_ => OpenStatistics());
            HideStatisticsCommand = new RelayCommand(_ => CloseStatistics());
            ConfirmNicknameCommand = new RelayCommand(_ => ConfirmNickname());
            EraseDataCommand = new RelayCommand(_ => EraseData());
            QuitCommand = new RelayCommand(_ => RequestClose?.Invoke());
        }

        public async Task InitializeState()
        {
            if (!StatMethods.Exists())
                NicknameMode(true);
            else
            {
                Stat = await StatMethods.LoadAsync();
                NicknameMode(false);
            }
        }

        private void NicknameMode(bool needNickname)
        {
            IsNicknameBoxVisible = needNickname;

            if (needNickname || IsStatsVisible)
                IsBlackVisible = true;
            else
                IsBlackVisible = false;

            if (needNickname == false && IsStatsVisible == false)
                IsMenuButtonsVisible = true;
            else
                IsMenuButtonsVisible = false;
        }

        private void OpenStatistics()
        {
            IsStatsVisible = true;
            IsBlackVisible = true;
            IsMenuButtonsVisible = false;
        }

        private void CloseStatistics()
        {
            IsStatsVisible = false;

            IsBlackVisible = IsNicknameBoxVisible;
            IsMenuButtonsVisible = !IsNicknameBoxVisible;
        }

        private async void ConfirmNickname()
        {
            string username = UserNameInput;
            string message = ValidationMethods.ValidNickNameCheck(username);

            if (message != "Дякую, ")
            {
                ShowMessage?.Invoke(message);
                return;
            }

            Stat = new Statistics(username, 0, 0, new Dictionary<char, int>(), 0, false, false, false);
            await StatMethods.SaveAsync(Stat);
            Stat = await StatMethods.LoadAsync();

            UserNameInput = string.Empty;
            NicknameMode(false);
            ShowMessage?.Invoke(message + username + "!");
        }

        private void EraseData()
        {
            bool confirmed = AskConfirm?.Invoke(
                "Ви точно хочете стерти свою статистику?") ?? false;

            if (!confirmed)
                return;

            Stat = new Statistics();
            StatMethods.Delete();

            NicknameMode(true);
        }


        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged(string infoAboutProperty)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(infoAboutProperty));
        }
    }
}
