
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace SoftwareDevelopmentHW
{
    public class Caravan
    {
        //извеждаме свойствата на двата обекта
        public int Id { get; set; }
        public string Model { get; set; }
        public int MinGuests { get; set; }
        public int MaxGuests { get; set; }
        public bool IsAvailable { get; set; }

        public Caravan(int id, string model, int minGuests, int maxGuests, bool isAvailable)
        {
            this.Id = id;
            this.Model = model;
            this.MinGuests = minGuests;
            this.MaxGuests = maxGuests;
            this.IsAvailable = isAvailable;
        }



        public void PrintInfo()
        {
            Console.WriteLine("ID:" + Id);
            Console.WriteLine("Model:" + Model);
            Console.WriteLine("Min Guests:" + MinGuests);
            Console.WriteLine("Max Guests:" + MaxGuests);
            Console.WriteLine("Is Available:" + IsAvailable);
        }


        public bool CanAccommodate(int guests)
        {
            return guests >= MinGuests && guests <= MaxGuests;

        }

        public bool Reserve()//trqbva da dobavq metod
        {
            if (IsAvailable)
            {
                IsAvailable = false;
                return true;
            }
            else
            {
                return false;
            }
        }

        public void Release()
        {
            IsAvailable = true;
        }

      

    }


}
