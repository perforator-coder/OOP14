using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Animals13._5
{
    internal class Fish:Animal
    {
        private double deep;
        private bool ER_deep;
        private string type_scale;
        public Fish(string type,int age,string habitat,string food,string type_scale,double deep) : base(type,age,habitat,food)
        {
            this.type_scale = type_scale;
            this.SetDeep = deep;
        }

        public double SetDeep
        {
            set 
            {
                if (value <= 0)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("ERROR: Глубина не может быть отрицательной");
                    Console.ResetColor();
                    ER_deep = true;
                }
                else
                {
                    deep = value;
                    ER_deep = false;
                }
            }
        }

        public override void Info()
        {
            if (!getER && !ER_deep)
            {
                Console.ForegroundColor = ConsoleColor.DarkBlue;
                Console.WriteLine($"Вид:{cettype}\nКоличество лет:{cetAge}\nМесто обитания:{gethabitat}\nПитается:{getfood}\nГлубина:{deep:f2}М\nТип чешуи:{type_scale}");
                Console.ResetColor();
            }
        }
    }
}
