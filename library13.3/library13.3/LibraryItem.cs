using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace library13._3
{
    internal class LibraryItem
    {
        private string autor;
        private bool er_autor;
        private string title;
        private bool er_title;
        private int age;
        private bool er_age;
        private bool status;


        protected LibraryItem(string autor, string title, int age, bool status)
        {
            this.cetTitle = title;
            this.cetAge = age;
            this.CetAutor = autor;
            this.status = status;
        }

        public string CetAutor
        {
            get { return autor; }
            set {
                if (String.IsNullOrWhiteSpace(value))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("ERROR: Строка с автором дожна быть заполнена.");
                    Console.ResetColor();
                    er_autor = true;
                }
                else
                {
                    autor = value;
                    er_autor = false;
                }
            }
        }

        public string cetTitle
        {
            get { return title; }
            set
            {
                if (String.IsNullOrWhiteSpace(value))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("ERROR: Строка с названием книги дожна быть заполнена.");
                    Console.ResetColor();
                    er_title = true;
                }
                else
                {
                    title = value;
                    er_title = false;
                }
            }
        }

        public int cetAge
        {
            get { return age; }
            set 
            {
                if (value < 0 || value > DateTime.Now.Year)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"ERROR:Дата книги не может быть меньше 0 или больше {DateTime.Now.Year}.");
                    Console.ResetColor();
                    er_age = true;
                } else
                {
                    age = value;
                    er_age = false;
                }
            }
        }
        public bool Getstatus
        {
            get { return status; }
            set { status = value; }
        }

        public bool getER_age
        {
            get { return er_age; }
        }
        public bool getER_title
        {
            get { return er_title; }
        }
        public bool getER_autor
        {
            get { return er_autor; }
        }
        public virtual void Take()
        {
            if (!er_age && !er_autor && !er_title && status == true)
            {
                status = false;
                Console.WriteLine("Предмет был взят.");
            }
            else if (status == false)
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

        public virtual void Return()
        {
            if (status == false)
            {
                status = true;
                Console.WriteLine("Предмет был возврашен.");
            }
            else if (status == true && er_age == false && er_autor == false && er_title == false)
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
        public virtual void Info()
        {
            if (!er_age && !er_autor && !er_title)
            {
                Console.WriteLine($"Назавние:{title}\nАвтор:{autor}\nГод издания:{age}\nДоступность:{status}");
            }
        }
    }
}
