using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    class Seat
    {
        public int Number { get; set; }
        public bool IsFree { get; set; }

        public Seat(int number, bool isFree)
        {
            Number = number;
            IsFree = isFree;
        }
    }
}
