using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace company13._1
{
    internal class Developer : Employee
    {
        private string lang_code;
        public Developer(string name, string work, string lang_code, int money, int year) : base(name, work, money, year)
        {
            this.lang_code = lang_code;
        }


        public string cetcode
        {
            get { return lang_code; }
            set { this.lang_code = value; }
        }
        public  void LangCode()
        {
            if (cet_er_name == false && cet_er_work == false)
            {
                Console.WriteLine($"{cetname} начинает писать код на {lang_code}.");
            }
        }
    }
}
