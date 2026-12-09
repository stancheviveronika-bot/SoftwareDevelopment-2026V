using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftwareDevelopmentHW
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Caravan caravan1 = new Caravan(1, "Family", 2, 5, true);
            Caravan caravan2 = new Caravan(2, "Mini", 1, 2, true);

            caravan1.PrintInfo();

            Console.WriteLine();

            
            caravan2.PrintInfo();

        }
    }
}
