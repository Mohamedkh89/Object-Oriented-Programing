using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_OOP_03.Interface
{
    internal interface IMytype
    {
        public int salary { get; set; }

        public void Myfun();

        public void Print()
        {
            Console.WriteLine("Welcome to interface");
        }
    }
}
