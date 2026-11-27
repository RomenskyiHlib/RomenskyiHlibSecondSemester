using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace Hangman.Model
{
    public class Statistics : INotifyPropertyChanged
    {
        private string nickname;
        private int wins;
        private int defeats;
        private Dictionary<Char, int>? letters;
        private bool exitEE;
        private bool hangmanEE;
        private bool whoIAmEE;

        public string Nickname
        {
            get { return nickname; }
            set { nickname = value; OnPropertyChanged(nameof(Nickname)); }
        }
        public int Wins
        {
            get { return wins; }
            set { wins = value; OnPropertyChanged(nameof(Wins)); }
        }
        public int Defeats
        {
            get { return defeats; }
            set { defeats = value; OnPropertyChanged(nameof(Defeats)); }
        }
        public Dictionary<Char, int>? Letters
        {
            get { return letters; }
            set { letters = value; OnPropertyChanged(nameof(Letters));
                OnPropertyChanged(nameof(ThreeFavLetter));
            }
        }
        public bool ExitEE
        {
            get { return exitEE; }
            set { exitEE = value; OnPropertyChanged(nameof(ExitEE));
                OnPropertyChanged(nameof(EasterEggs));
            }
        }
        public bool HangmanEE
        {
            get { return hangmanEE; }
            set { hangmanEE = value; OnPropertyChanged(nameof(HangmanEE));
                OnPropertyChanged(nameof(EasterEggs));
            }
        }
        public bool WhoIAmEE
        {
            get { return whoIAmEE; }
            set { whoIAmEE = value; OnPropertyChanged(nameof(WhoIAmEE));
                OnPropertyChanged(nameof(EasterEggs));
            }
        }

        [JsonIgnore]
        public string ThreeFavLetter
        {
            get
            {
                string result = "";
                if (letters != null)
                {
                    var topLetters = (from letter in letters
                                      orderby letter.Value descending
                                      select letter.Key).Take(3).ToList();
                    
                    for (int i = 0; i < topLetters.Count; i++)
                    {
                        if (i > 0)
                        {
                            result += ", ";
                        }
                        result += topLetters[i];
                    }
                }
                return result;
            }
        }
        [JsonIgnore]
        public int EasterEggs{
            get {
                int counter = 0;
                counter += ExitEE ? 1 : 0;
                counter += HangmanEE ? 1 : 0;
                counter += WhoIAmEE ? 1 : 0;
                return counter; 
            }
        }

        public Statistics() 
        {
            Nickname = "Unknown";
            Wins = 0;
            Defeats = 0;
            Letters = new Dictionary<Char, int>();
            ExitEE = false;
            HangmanEE = false;
            WhoIAmEE = false;
        }
        public Statistics(string nickname,int wins,int defeats, Dictionary<Char, int>? letters,int easterEggs, bool exitEE, bool hangmanEE, bool whoIAmEE)
        {
            Nickname = nickname;
            Wins = wins;
            Defeats = defeats;
            Letters = letters ?? new Dictionary<char, int>();
            ExitEE = exitEE;
            HangmanEE = hangmanEE;
            WhoIAmEE = whoIAmEE;
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged(string infoAboutProperty)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(infoAboutProperty));
        }
        public override string ToString()
        {
            return $"Nickname:{Nickname},Wins:{Wins},Defeats:{Defeats},Favourites letters:{ThreeFavLetter},EasterEggs:{EasterEggs}";
        }
        
    }
}
