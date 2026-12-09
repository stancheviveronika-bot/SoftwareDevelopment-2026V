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



    }
    
    }
