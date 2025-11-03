using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace acBank13._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
           
            CheckAC igor = new CheckAC("Игорь",17,0);
            SaveAC igor2 = new SaveAC("Игорь",17,0,5);
            CreditAC test = new CreditAC("олег",18,0,30,100000,4);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Проверяемый акаунт");
            Console.ResetColor();
            igor.CheckOverdraft();
            igor.Add(100000);
            igor.CheckOverdraft();
            igor.TakeDraft();
            igor.Take(100000);
            igor.Take(100000);
            igor.Take(100000);
            igor.Add(150000);
            Console.ReadKey();
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Cберегательный акаунт");
            Console.ResetColor();   
            igor2.Add(15);
            igor2.Take(5);
            igor2.ApplyProc();
            Console.ReadKey();
            Console.Clear();
            Console.ForegroundColor= ConsoleColor.Green;
            Console.WriteLine("Кредитный акаунт.");
            Console.ResetColor();
            test.CreditLimit();
            test.TakeCredit(10000,5);
            test.FullCredit(10000);




        }
    }
}
