using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace company13._1
{
    internal class Employee
    {
        private string name;
        private bool er_name;
        private string work;
        private bool er_work;
        private int money;
        private int year;

        public Employee(string name, string work, int money, int year)
        {
            this.cetname = name;
            this.cetwork = work;
            this.money = money;
            this.year = year;
        }

        public string cetname
        {
            get { return name; }
            set
            {
                if (String.IsNullOrWhiteSpace(value))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("ERROR: Имя не может быть пустым.");
                    Console.ResetColor();
                    er_name = true;
                }
                else
                {
                    name = value;
                    er_name= false;
                }
            }
        }
        public string cetwork
        {
            get { return work; }
            set
            {
                if (String.IsNullOrWhiteSpace(value))
                {

                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("ERROR: Строка с работой не может быть пустым.");
                    Console.ResetColor();
                    er_work = true;
                }
                else
                {
                    work = value;
                    er_work = false;
                }
            }
        }
        public bool cet_er_name
        {
            get { return er_name; }
        }
        public bool cet_er_work
        {
            get { return er_work; }
        }

        public int cetyear
        {
            get { return year; }
            set { year = value; }
        }

        public int cetmoney
        {
            get { return money; }
            set { money = value; }
        }

        
    }
}
