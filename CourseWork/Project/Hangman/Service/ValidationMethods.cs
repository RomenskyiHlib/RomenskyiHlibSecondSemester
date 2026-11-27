using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hangman.Service
{
    public static class ValidationMethods
    {
        public static string ValidNickNameCheck(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                return "Ви нічого не забули?";
            string normalized = username.Trim().ToLower().Replace('`', '\'').Replace('’', '\'');

            if (normalized == "шибениця")
                return "Цікаве ім'я. Але пораджу вибрати інше.";
            if (normalized == "я")
                return "Нумо конкретніше.";
            if (normalized == "ім'я")
                return "Оригінально.";

            return "Дякую, ";
        }
    }
}
