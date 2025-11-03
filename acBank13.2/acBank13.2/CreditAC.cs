using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace acBank13._2
{
    internal class CreditAC:BaseAC
    {
        //минимальный ежемесячный взнос 
        private double minPay;
        //доход клиента
        private int Pay_user;
        //скрок кредита в месяцах
        private int month;
        //состояние кредита
        private bool Credit = false;
        //кредитный лимит
        private double Limitcredit;
        //взятый кредит
        private double take_user_credit;
        public CreditAC(string name, int ID, int balans, double minPay,int Pay_user,int month) : base(name, ID, balans)
        {
            if (minPay < 0 || Pay_user < 0 || month < 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("ERROR: Минимальный взнос в процентах и доходы пользователя,а также месяц не могут быть нулем");
                Console.ResetColor();
            }
            else if (minPay > 100)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("ERROR: минимальный месячный взнос не может быть больше 100%");
                Console.ResetColor();
            }
            else
            {
                this.month = month;
                this.minPay = minPay / 100;
                this.Pay_user = Pay_user;
            }
        }
        public void CreditLimit()
        {
            //сколько может заплатить за месяц
            double tmp_1 = Pay_user * minPay;
            // мас сумма кредита
            double tmp_2 =  tmp_1 * month;
            //снижение на неплановые затраты
            Limitcredit = Math.Round( tmp_2 * 0.8,2);
            Console.WriteLine($"Минимальный кредитный счет {Limitcredit}.");
        }
        public void TakeCredit(double want_credit,int Mouth)
        {
            if (!Credit && want_credit <= Limitcredit)
            {
                Credit = true;
                Console.WriteLine($"Кредит оформлен на {want_credit}");
                take_user_credit = want_credit;
                CetBalans += want_credit;
                Console.WriteLine($"Баланс {Cetname}:{CetBalans}");
                Console.WriteLine($"Погасить кредит до {DateTime.Now.AddMonths(Mouth)}");
            }
            else if (Credit)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("ERROR: Кредит уже взят");
                Console.ResetColor();
            }
            else if (want_credit > Limitcredit) 
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("ERROR: Сумма кредита больше чем лимит.");
                Console.ResetColor();
            }
        }
        public void FullCredit(double input)
        {
            if (Credit)
            {
                take_user_credit -= input;
                Console.WriteLine($"Введено {input},Осталось {take_user_credit}.");
            }
            else if (input <= 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("ERROR: Взнос для погашения кредита не может быть меньше нуля.");
                Console.ResetColor();
            }
            else 
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("ERROR: У пользователя нет кредита.");
                Console.ResetColor();
            }
            if (take_user_credit <= 0)
            {
                Console.WriteLine("Кредит успешно погашен.");
                Credit = false;
                take_user_credit = 0;
            }
        }

    }
}
