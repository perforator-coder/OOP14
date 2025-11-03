using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace acBank13._2
{
    internal class BaseAC
    {
        private string name;
        private bool er_name;
        private int ID ;
        private double balans;

       protected BaseAC(string name, int ID, int balans)
        {
            this.Cetname = name;
            this.ID = ID;
            this.CetBalans = balans;
        }

        public string Cetname
        {
            get { return name; }
            set
            {
                if (String.IsNullOrWhiteSpace(value))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("ERROR: Строка с именем не может быть пустым.");
                    Console.ResetColor();
                    er_name = true;
                }
                else
                {
                    er_name = false;
                    name = value;
                }
            }
        }
        public int Getid
        {
            get { return ID; }
        }

        public double CetBalans
        {
            get { return balans; }
            set
            {
               balans = value;
            }
        }

        public bool GetER
        {
            get { return er_name; }
        }
    }
}
