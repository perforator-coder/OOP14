using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace acBank13._2
{
    internal class SaveAC:BaseAC
    {
        private double Rate;

        public SaveAC(string name,int ID,int balans,double Rate):base(name,ID,balans)
        {
            if (Rate <= 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("ERROR: Процентная ставка не может быть меньше или равно нулю.");
                Console.ResetColor();
            }
            else 
            {
                this.Rate = Rate / 100;
            }
        }

        public void Take(int take)
        {
            if (CetBalans > take)
            {
                CetBalans -= take;
                Console.WriteLine($"Взято {take},баланс:{CetBalans}");
            }
            else
            {
                Console.ForegroundColor= ConsoleColor.Yellow;
                Console.WriteLine("ERROR: На балансе не хватает средств.");
                Console.ResetColor();
            }
        }

        public void Add(int add)
        {
            if (add <= 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("ERROR: Пополнение счета не может быть отрицательным.");
                Console.ResetColor();
            }
            else 
            {

                CetBalans += add;
                Console.WriteLine($"Занесено на счет {add},баланс:{CetBalans}");
            }
        }

        public void ApplyProc()
        {
            double tmp = CetBalans * Rate;
            CetBalans += tmp;
            Console.WriteLine($"Применены проценты к счету {Cetname}, баланс: {CetBalans}");
        }

    }
}
