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
            /*
      // Старият вариант на кода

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

      //Проверка на метода CanAccommodate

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

      bool reservedAgain = caravan1.Reserve();

      Console.WriteLine("Second reserve result: " + reservedAgain);

      caravan1.PrintInfo();

      Console.WriteLine();

      caravan2.PrintInfo();

      Console.WriteLine();

      //Освобождаваме

      caravan1.Release();

      Console.WriteLine("After Release:");

      caravan1.PrintInfo();

      Console.WriteLine();

      caravan2.PrintInfo();

      Console.WriteLine();

      //Проверка на метода FindById

      Console.WriteLine("Въведи Id на караваната:");

      int id;

      bool isNumber = int.TryParse(Console.ReadLine(), out id);

      if (!isNumber)
      {
          Console.WriteLine("Невалиден формат");
      }
      else if (id <= 0)
      {
          Console.WriteLine("Id трябва да е положително");
      }
      else
      {
          Caravan found = FindById(caravans, id);

          if (found == null)
          {
              Console.WriteLine("Няма каравана с такова Id");
          }
          else
          {
              Console.WriteLine("Намерена каравана:");

              found.PrintInfo();

              Console.WriteLine("Въведи брой гости:");

              int guests;

              bool isValidNumber = int.TryParse(Console.ReadLine(), out guests);

              if (!isValidNumber)
              {
                  Console.WriteLine("Невалиден формат");
              }
              else if (guests <= 0)
              {
                  Console.WriteLine("Броят гости трябва да е положителен");
              }
              else
              {
                  bool suitable = found.CanAccommodate(guests);

                  if (suitable)
                  {
                      Console.WriteLine("Караваната е подходяща");
                  }
                  else
                  {
                      Console.WriteLine("Караваната не е подходяща");
                  }
              }
          }
      }

      Console.WriteLine();

      //Проверка на оригиналния обект

      caravan1.PrintInfo();

      Console.WriteLine();

      Console.WriteLine("Свободни каравани:");

      List<Caravan> availableCaravans = GetAvailableCaravans(caravans);

      if (availableCaravans.Count == 0)
      {
          Console.WriteLine("Няма свободни каравани");
      }
      else
      {
          foreach (Caravan caravan in availableCaravans)
          {
              caravan.PrintInfo();

              Console.WriteLine();
          }
      }

      Console.ReadKey();
      */

            //написано по-подредено
            Caravan caravan1 = new Caravan(1, "Family", 2, 5, true);
            Caravan caravan2 = new Caravan(2, "Mini", 1, 2, true);
            Caravan caravan3 = new Caravan(3, "Adventure", 4, 8, true);

            List<Caravan> caravans = new List<Caravan>();

            caravans.Add(caravan1);
            caravans.Add(caravan2);
            caravans.Add(caravan3);

            //всички каравани
            Console.WriteLine("Всички каравани:");

            foreach (Caravan caravan in caravans)
            {
                caravan.PrintInfo();
                Console.WriteLine();
            }

            //въвеждаме Id
            Console.WriteLine("Въведи Id на караваната:");

            int id;
            bool isNumber = int.TryParse(Console.ReadLine(), out id);

            if (!isNumber)
            {
                Console.WriteLine("Невалиден формат");
            }
            else if (id <= 0)
            {
                Console.WriteLine("Id трябва да е положително");
            }
            else
            {
                //търсим караваната
                Caravan found = FindById(caravans, id);

                if (found == null)
                {
                    Console.WriteLine("Няма каравана с такова Id");
                }
                else
                {
                    Console.WriteLine("Намерена каравана:");

                    found.PrintInfo();

                    Console.WriteLine("Въведи брой гости:");

                    int guests;
                    bool isValidNumber = int.TryParse(Console.ReadLine(), out guests);

                    if (!isValidNumber)
                    {
                        Console.WriteLine("Невалиден формат");
                    }
                    else if (guests <= 0)
                    {
                        Console.WriteLine("Броят гости трябва да е положителен");
                    }
                    else
                    {
                        bool suitable = found.CanAccommodate(guests);

                        if (suitable)
                        {
                            Console.WriteLine("Караваната е подходяща");

                            bool reserved = found.Reserve();

                            Console.WriteLine("Reserve result: " + reserved);

                           

                            found.PrintInfo();
                        }
                        else
                        {
                            Console.WriteLine("Караваната не е подходяща");
                        }
                    }
                }
            }

            //свободните каравани
            Console.WriteLine();

            Console.WriteLine("Свободни каравани:");

            List<Caravan> availableCaravans =
                GetAvailableCaravans(caravans);

            if (availableCaravans.Count == 0)
            {
                Console.WriteLine("Няма свободни каравани");
            }
            else
            {
                foreach (Caravan caravan in availableCaravans)
                {
                    caravan.PrintInfo();
                    Console.WriteLine();
                }
            }

            Console.ReadKey();
        }

        //метод за търсене на каравана по Id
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

        //метод за намиране на всички свободни каравани
        static List<Caravan> GetAvailableCaravans(List<Caravan> caravans)
        {
            //създаваме нов празен списък
            List<Caravan> availableCaravans = new List<Caravan>();

            //обхождаме всички каравани
            foreach (Caravan caravan in caravans)
            {
                //проверяваме далие свободна
                if (caravan.IsAvailable == true)
                {
                    availableCaravans.Add(caravan);
                }
            }

            //връщаме новия списък
            return availableCaravans;
        }
    }




}
    
   

     
