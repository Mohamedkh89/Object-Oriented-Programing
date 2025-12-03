 using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_OOP_03.Interface
{
    internal class Mytype : IMytype
    {
        public int salary { get ; set ; } // autoprop

        public void Myfun()
        {
            Console.WriteLine("Hello Route");
        }
    }
}
