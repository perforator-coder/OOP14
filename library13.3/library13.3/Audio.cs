using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace library13._3
{
    internal class Audio: LibraryItem
    {
        private int wide_min;
        private bool drector;
        public Audio(string autor, string title, int age, bool status, int wide_min, bool drector) : base(autor, title, age, status)
        {
            this.wide_min = wide_min;
            this.drector = drector;
        }


        public override void Info()
        {
            if (!getER_age && !getER_autor && !getER_title)
            {
                string tmp;
                if (drector == true) { tmp = "Есть"; }
                else { tmp = "Нет"; }
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Класс Audio.");
                Console.WriteLine($"Назавние:{cetTitle}\nАвтор:{CetAutor}\nГод издания:{cetAge}\nДиктор:{tmp}\nПродожительность в минутах:{wide_min}\nДоступность:{Getstatus}");
                Console.ResetColor();
            }
        }
    }
}
