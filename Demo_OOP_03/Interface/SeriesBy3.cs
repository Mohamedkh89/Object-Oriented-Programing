using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_OOP_03.Interface
{
    internal class SeriesBy3 : Iseries
    {
        public int Current { get; set; }

        public void GetNext()
        {
            Current += 3;
        }

       
    }
}
