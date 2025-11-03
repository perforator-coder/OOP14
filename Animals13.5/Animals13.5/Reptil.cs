using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Animals13._5
{
    internal class Reptil:Animal
    {
        private double temp;
        private string type_skin;

        public Reptil(string type, int age, string habitat, string food, double temp, string type_skin) : base(type, age, habitat, food)
        {
            this.temp = temp;
            this.type_skin = type_skin;
        }



        public override void Info()
        {
            if (!getER)
            {
                Console.ForegroundColor = ConsoleColor.DarkBlue;
                Console.WriteLine($"Вид:{cettype}\nКоличество лет:{cetAge}\nМесто обитания:{gethabitat}\nПитается:{getfood}\nКонфортная температура:{temp:F2}\nТип кожи:{type_skin}");
                Console.ResetColor();
            }
        }
    }
}
