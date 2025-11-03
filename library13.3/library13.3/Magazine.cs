using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace library13._3
{
    internal class Magazine:LibraryItem
    {
        private int ID;
        private int wive;

        public Magazine(string autor,string title,int age,bool status,int ID,int wive) : base(autor,title,age,status)
        {
            this.ID = ID;
            this.wive = wive;
        }

        public override void Info()
        {
            if (!getER_age && !getER_autor && !getER_title)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Класс Magazine");
                Console.WriteLine($"Назавние:{cetTitle}\nАвтор:{CetAutor}\nГод издания:{cetAge}\nID:{ID}\nПродожительность выпуска в днях:{wive}\nДоступность:{Getstatus}");
                Console.ResetColor();
            }
        }
    }
}
