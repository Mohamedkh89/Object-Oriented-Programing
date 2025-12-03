using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_OOP_03.Binding
{
    internal class FullTimeEmployee : Employee
    {
        public decimal Salary { get; set; }

        public new void Myfun1()
        {
            Console.WriteLine("Iam Fulltime");
        }

        public override void Myfun2()
        {
            Console.WriteLine($"Employee: \nId = {Id}\nName = {Name}\nAge = {Age}\nsalary is {Salary}");
        }
    }
}
