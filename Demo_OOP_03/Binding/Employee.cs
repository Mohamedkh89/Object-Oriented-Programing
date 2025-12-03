using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_OOP_03.Binding
{
    internal class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }

        public void Myfun1()
        {
            Console.WriteLine("Iam Employee");
        }

        public virtual void Myfun2()
        {
            Console.WriteLine($"Employee: \nId = {Id}\nName = {Name}\nAge = {Age}");
        }


    }
}
