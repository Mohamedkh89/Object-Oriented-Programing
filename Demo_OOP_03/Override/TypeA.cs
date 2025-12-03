using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_OOP_03.Override
{
    internal class TypeA
    {
        public int A { get; set; }
        public TypeA(int _a)
        {
            A = _a;
        }
        public void Myfun1()
        {
            Console.WriteLine("Iam Parent");
        }

        public virtual void Myfun2()
        {
            Console.WriteLine($"Type A is {A}");
        }

    }
}
