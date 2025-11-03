using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Animals13._5
{
    internal class Bird:Animal
    {
        private double scope;
        private bool ER_scope;
        private string type_nest;

        public Bird(string type, int age, string habitat, string food,string type_nest,double scope) : base(type, age, habitat, food)
        {
            this.type_nest = type_nest;
            this.Cetscope = scope;
        }

        public double Cetscope
        {
            set
            {
                if (value < 0)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("ERROR:Размах крыльев не может быть меньше 0");
                    Console.ResetColor();
                    ER_scope = true;
                }
                else
                {
                    scope = value;
                    ER_scope = false;
                }
            }
        }



        public override void Info()
        {
            if (!getER && !ER_scope)
            {
                Console.ForegroundColor = ConsoleColor.DarkBlue;
                Console.WriteLine($"Вид:{cettype}\nКоличество лет:{cetAge}\nМесто обитания:{gethabitat}\nПитается:{getfood}\nРазмах крыльев:{scope:F2}\nТип Гнездования:{type_nest}");
                Console.ResetColor();
            }
        }
    }
}
