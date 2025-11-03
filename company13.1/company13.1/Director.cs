using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace company13._1
{
    internal class Director :Employee
    {
        private string sector;

        public Director(string name,string work,string sector,int money,int year):base(name,work,money,year) 
        {
            this.sector = sector;
        }

        public string getSector
        {
            get { return sector; }
            set { sector = value; }
        }
        public void cetmoney_sector(int money)
        {
            if (cet_er_name == false && cet_er_work == false)
            {
                Console.WriteLine($"{cetname} утвердил бюджет {sector} в размере {money} рублей.");
            }
        }
    }
}
