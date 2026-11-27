using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hangman
{
    internal static class LinesMethods
    {
        private static Random random = new Random();
        public static string GoodLines()
        {
            List<string> goodLines = new List<string> { "Непогано. Скажіть тоді, будь ласка: яка наступна літера?", "Йдете добре. Спробуйте триматися у такому темпі й надалі.", "Вам добре таланить. Нумо перевіримо, наскільки довго." };
            int index = random.Next(goodLines.Count);
            return goodLines[index];

        }

        public static string BadLines()
        {
            List<string> badLines = new List<string> { "Обережно з такими відповідями. Кількість спроб обмежена.", "Помилка.", "Спробуйте так більше не відповідати.", "Ні-ні-ні-ні. Подумайте краще." };
            int index = random.Next(badLines.Count);
            return badLines[index];

        }
        public static string Reaction(bool reaction)
        {
            if (reaction)
                return GoodLines();
            else;
            return BadLines();
        }
    }
}
