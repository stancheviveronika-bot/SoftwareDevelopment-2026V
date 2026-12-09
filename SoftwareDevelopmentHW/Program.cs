using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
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
                Caravan caravan3 = new Caravan(3, "Adventure", 4, 8, true);

                List<Caravan> caravans = new List<Caravan>();

                caravans.Add(caravan1);
                caravans.Add(caravan2);
                caravans.Add(caravan3);


                caravan1.PrintInfo();

                Console.WriteLine();

                caravan2.PrintInfo();

                Console.WriteLine();


                //\Проверка на метода CanAccommodate
                bool result1 = caravan1.CanAccommodate(2);
                bool result2 = caravan1.CanAccommodate(5);
                bool result3 = caravan1.CanAccommodate(1);
                bool result4 = caravan2.CanAccommodate(3);

                Console.WriteLine("Family with 2 guests: " + result1);
                Console.WriteLine("Family with 5 guests: " + result2);
                Console.WriteLine("Family with 1 guest: " + result3);
                Console.WriteLine("Mini with 3 guests: " + result4);

                Console.WriteLine();


                //Проверка на метода Reserve
                bool reserved = caravan1.Reserve();

                Console.WriteLine("Reserve result: " + reserved);

                caravan1.PrintInfo();

                Console.WriteLine();

                caravan2.PrintInfo();

                Console.WriteLine();


                //oсвобождаваме
                caravan1.Release();

                Console.WriteLine("After Release:");

                caravan1.PrintInfo();

                Console.WriteLine();

                caravan2.PrintInfo();

                Console.WriteLine();


                //Проверка на метода findbyid
                Caravan found = FindById(caravans, 2);

                if (found == null)
                {
                    Console.WriteLine("Няма каравана с такова Id");
                }
                else
                {
                    Console.WriteLine("Намерена каравана:");

                    found.PrintInfo();

                    Console.WriteLine();

                    bool result = found.Reserve();

                    Console.WriteLine("Reserve result: " + result);

                    Console.WriteLine();

                    found.PrintInfo();
                }

                Console.WriteLine();

                ///Проверка на оригиналния обект
                caravan2.PrintInfo();

                Console.ReadKey();
            }


            //Метод за търсене по Id
            static Caravan FindById(List<Caravan> caravans, int id)
            {
                foreach (Caravan caravan in caravans)
                {
                    if (caravan.Id == id)
                    {
                        return caravan;
                    }
                }

                return null;
            }

        }

    }
