using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_OOP_03.Override
{
    internal class TypeB : TypeA
    {
        public int B { get; set; }
       public TypeB(int _A, int _B) : base(_A)
        {
            B = _B;
        }

        public new void Myfun1()
        {
            Console.WriteLine("Iam Child");
        }

        public override void Myfun2()
        {
            Console.WriteLine($"Type B is {A}");
        }
    }
}
