using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace acBank13._2
{
    internal class CheckAC : BaseAC
    {
        private double Overdraft;
        private bool Overdr_take = false;
        private List<int> Sum = new List<int>();
        public CheckAC(string name, int ID, int balans) : base(name, ID, balans)
        {

        }

        public void Add(int sum)
        {
            if (Overdr_take)
            {

                CetBalans += sum;
                Console.WriteLine($"Было введено на счет {sum}, баланс {CetBalans}.");
               
                if (CetBalans >= 0 && Overdr_take)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("Кредит успешно погашен");
                    Console.ResetColor();
                    Overdr_take = false;
                }
                return;
            }
            CetBalans += sum;
            Console.WriteLine($"Было введено на счет {sum}, баланс {CetBalans}."); 
            Sum.Add(sum);
            
        }

        public void Take(int Sum)
        {   if (Overdr_take && CetBalans + Overdraft >= 0 && CetBalans + Overdraft >= Sum )
            {
                CetBalans -= Sum;
                Console.WriteLine($"Было взято со счета {Cetname} ,{Sum},баланс {CetBalans}.");
                return;
            }
            else if (Overdr_take && CetBalans + Overdraft <= 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("ERROR:Овердрафт закончился.\nВведите деньги для погашения кредита.");
                Console.ResetColor();
                return;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("ERROR:баланс меньше или равен нулю.\nПополните баланс или возьмите Драфт кредит.");
                Console.ResetColor();
                return;
            }

        }

        public void CheckOverdraft()
        {
            if (Sum.Count == 0) 
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("ERROR: Нет не единого пополнения");
                Console.ResetColor();
                return;
            }
            if (Overdr_take)
            {
                Console.ForegroundColor= ConsoleColor.Yellow;
                Console.WriteLine("ERROR: Овердрафт кредит уже взят.");
                Console.ResetColor();
                return;
            }
            int tmp_all_input = 0;
            foreach (int op_cost in Sum)
            {
                tmp_all_input += op_cost;
            }
            int all_oper = Sum.Count;
            int tmp_middle_sim = tmp_all_input / all_oper;

            Overdraft = tmp_middle_sim * 1.5;
            Console.WriteLine($"Сумма овердрафта для {Cetname} = {Overdraft}");

        }

        public void TakeDraft()
        {
            if (Overdraft == 0 || Overdr_take)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("ERROR: Кредит уже взят.");
                Console.ResetColor();
                return;
            }
            Console.WriteLine("Был взят овердрафт кредит.");
            Overdr_take = true;
           
        }
        public void Show()
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine(CetBalans);
            Console.ResetColor ();
        }
    }
}
