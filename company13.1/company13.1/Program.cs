using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace company13._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Manager igor = new Manager("игорь", "отдел контроля", 26, 150000, 2013);
            Developer simen = new Developer("Семен", "Middle-программист", "C#", 200000, 2023);
            Developer max = new Developer("Максим", "Middle-программист", "C#", 190000, 2020);
            Director oleg = new Director("Олег", "Директор", "Отдел разработки", 150000, 2000);
            igor.setWorkers(new List<Developer>() {simen,max } );
            igor.Startwork();
            
        }
    }
}
