using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Animals13._5
{
    internal class Namal:Animal
    {
        private string type_ms;
        private int pregnant;
        private bool er_preg;
        public Namal(string type, int age, string habitat, string food, string type_ms, int pregnant) : base(type, age, habitat, food)
        {
            this.type_ms = type_ms;
            this.pregnant = pregnant;
        }
        public int Cetperg
        {
            set 
            {
                if (value < 0)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("ERROR:Продожительность беремености не может быть меньше 0");
                    Console.ResetColor();
                    er_preg = true;
                }
                else
                {
                    pregnant = value;
                    er_preg = false;
                }
            }
        }

        public override void Info()
        {
            if (!getER && !er_preg)
            {
                Console.ForegroundColor = ConsoleColor.DarkBlue;
                Console.WriteLine($"Вид:{cettype}\nКоличество лет:{cetAge}\nМесто обитания:{gethabitat}\nПитается:{getfood}\nПродолжительность беремености:{pregnant}\nТип меха:{type_ms}");
                Console.ResetColor();
            }
        }
    }
}
