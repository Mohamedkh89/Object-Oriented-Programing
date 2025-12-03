using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_OOP_03.Binding
{
    internal class PartTimeEmp : Employee
    {
        public decimal HourRate { get; set; }
        public int CountOfHour { get; set; }

        public new void Myfun1()
        {
            Console.WriteLine("Iam PartTime");
        }

        public override void Myfun2()
        {
            Console.WriteLine($"Employee: \nId = {Id}\nName = {Name}\nAge = {Age}\nHourRate is {HourRate}\ncount {CountOfHour}");
        }
    }
}
