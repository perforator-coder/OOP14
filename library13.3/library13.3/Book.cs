using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace library13._3
{
    internal class Book : LibraryItem
    {
        private int ID;
        private int Pages;
        public Book(string autor, string title, int age, bool status,int pages,int ID) : base(autor, title, age, status)
        {
            this.Pages = pages;
            this.ID = ID;
        }

        public override void Info()
        {
            if (!getER_age && !getER_autor && !getER_title)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Класс Book");
                Console.WriteLine($"Назавние:{cetTitle}\nАвтор:{CetAutor}\nГод издания:{cetAge}\nID:{ID}\nСтраниц:{Pages}\nДоступность:{Getstatus}");
                Console.ResetColor();
            }
        }

    }
}
