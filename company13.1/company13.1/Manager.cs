using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace company13._1
{
    internal class Manager : Employee
    {
        private int max_workers;
        private List<Developer> developers = new List<Developer>();
        public Manager(string name, string work,int max_workers, int money, int year) : base(name, work, money, year)
        {
            this.max_workers = max_workers;   
        }

        public int cetwokers
        {
            get { return max_workers; }
            set { max_workers = value; }
        }

        public void setWorkers(List<Developer> devs)
        {
            foreach ( var dev in devs )
            {
                developers.Add( dev );  
            }
        }
        public void Startwork()
        {
            Console.WriteLine($"{cetname} заставляет работать разработчиков.");
            foreach (var dev in developers)
            {
                dev.LangCode();
            }
        }
        public void Startconfer()
        {
            if (cet_er_name == false && cet_er_work == false)
            {
                Console.WriteLine($"{cetname} начинает собрание с {max_workers} человек.");
            }
        }
    }
}
