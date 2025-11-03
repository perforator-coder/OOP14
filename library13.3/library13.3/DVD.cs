using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace library13._3
{
    internal class DVD :LibraryItem
    {
        private int wide_min;
        private double rating;
        private bool er_rating;
        public DVD(string autor, string title, int wide_min,double rating, int age, bool status) : base(autor, title, age, status)
        {
            this.wide_min = wide_min;
            this.CetRating = rating;
        }
        public double CetRating
        {
            set 
            {
                if (value < 0 || value > 5)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("ERROR: рейтинг не в диапозоне от 0-5.");
                    Console.ResetColor();
                    er_rating = true;
                }
                else 
                {
                    rating = value;
                    er_rating = false;
                }
            }
        }


        public override void Take()
        {
            if (!getER_title && !getER_autor && !getER_age && Getstatus == true && er_rating == false)
            {
                Getstatus = false;
                Console.WriteLine("Предмет был взят.");
            }
            else if (Getstatus == false)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("ERROR: Предмет уже взят.");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("ERROR: Неизвестная ошибка.");
                Console.ResetColor();
            }
        }

        public override void Return()
        {
            if (Getstatus == false)
            {
                Getstatus = true;
                Console.WriteLine("Предмет был возврашен.");
            }
            else if (Getstatus == true && er_rating == false && getER_age == false && getER_autor == false && getER_title)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("ERROR: Предмет уже в библиотеке.");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("ERROR: Неизвестная ошибка.");
                Console.ResetColor();
            }
        }
        public override void Info()
        {
            if (!getER_age && !getER_autor && !getER_title && !er_rating)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Класс DVD");
                Console.WriteLine($"Назавние:{cetTitle}\nАвтор:{CetAutor}\nГод издания:{cetAge}\nПродожительность в минутах:{wide_min}\nРейтинг:{rating:F2}\nДоступность:{Getstatus}");
                Console.ResetColor();
            }
        }
    }
}
