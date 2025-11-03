using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Animals13._5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Animal[] test = { new Reptil("test", 16, "Савана", "Насекомые", 22, "er"), new Namal("Мамал", 17, "test", "Насекомые", "белый", 0), new Bird("Птица", 5, "Лес", "test", "Дупло", -1), new Fish("Рыба",2,"Пруд","Черви","er",3) };
            foreach (var item in test)
            {
                item.Info();
                Console.ReadKey();
                Console.Clear();
            }
        }
    }
}
