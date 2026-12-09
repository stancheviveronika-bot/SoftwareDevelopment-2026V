using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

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

            Console.WriteLine();


            ///проверка на метода CanAccommodate
            bool result1 = caravan1.CanAccommodate(2);
            bool result2 = caravan1.CanAccommodate(5);
            bool result3 = caravan1.CanAccommodate(1);
            bool result4 = caravan2.CanAccommodate(3);

            Console.WriteLine(result1);
            Console.WriteLine(result2);
            Console.WriteLine(result3);
            Console.WriteLine(result4);


            Console.WriteLine();

            ///Проверка на метода Reserve
            bool reserved = caravan1.Reserve();
            Console.WriteLine(reserved);

             //Показваме състоянието след резервиране
            caravan1.PrintInfo();
            Console.WriteLine();
            caravan2.PrintInfo();

            Console.WriteLine();

            //Освобождаваме първата каравана
            caravan1.Release();

            Console.WriteLine("След освобождаване:");
            //Показваме състоянието след освобождаване
            caravan1.PrintInfo();
            Console.WriteLine();
            caravan2.PrintInfo();
        }
    }
}
