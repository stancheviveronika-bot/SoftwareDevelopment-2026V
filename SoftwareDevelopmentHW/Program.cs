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

            Console.WriteLine("Първа каравана:");
            Console.WriteLine(caravan1.Id);
            Console.WriteLine(caravan1.Model);
            Console.WriteLine(caravan1.MinGuests);
            Console.WriteLine(caravan1.MaxGuests);
            Console.WriteLine(caravan1.IsAvailable);

            Console.WriteLine();

            
            Console.WriteLine("Втора каравана:");
            Console.WriteLine(caravan2.Id);
            Console.WriteLine(caravan2.Model);
            Console.WriteLine(caravan2.MinGuests);
            Console.WriteLine(caravan2.MaxGuests);
            Console.WriteLine(caravan2.IsAvailable);

        }
    }
}
