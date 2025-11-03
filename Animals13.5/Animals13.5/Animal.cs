using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Animals13._5
{
    internal abstract class Animal
    {
        private string type;
        private int age;
        private bool er_age;
        private string habitat;
        private string food;

        public Animal(string type, int age, string habitat, string food)
        {
            this.type = type;
            this.cetAge = age;
            this.food = food;
            this.habitat = habitat;
        }

        public string gethabitat
        {
            get { return habitat; }
        }
        public string getfood
        {
            get { return food; }
        }
        public string cettype
        {
            get { return type; }
            set { type = value; }
        }

        public int cetAge
        {
            get { return age; }
            set
            {
                if (value < 0)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("ERROR: возраст не может быть меньше 0.");
                    Console.ResetColor();
                    er_age = true;
                }
                else
                {
                    age = value;
                    er_age = false;
                }
            }
        }

        public bool  getER
        {
            get { return er_age; }
        }

        public abstract void Info();
    }
}
