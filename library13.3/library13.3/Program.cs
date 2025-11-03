using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace library13._3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            LibraryItem[] test = { new Book("test", "test", 1700, true, 100, 124), new Magazine("test", "test2", 1623, true, 18, 15),new DVD("test", "test", 23, 5.0, 2015, true),new Audio("test","testtitle",2011,true,60,true) };
            foreach (var item in test)
            {
                item.Info();
                item.Take();
                item.Info();
                item.Return();
                Console.ReadKey();
                Console.Clear();
            }


        }
    }
}
