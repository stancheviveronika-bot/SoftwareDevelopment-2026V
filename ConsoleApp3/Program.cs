using ConsoleApp3;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoloHW4
{
   
        class Program
        {
            static List<Seat> GetFreeSeats(List<Seat> seats)
            {
                List<Seat> freeSeats = new List<Seat>();

                foreach (Seat seat in seats)
                {
                    if (seat.IsFree == true)
                    {
                        freeSeats.Add(seat);
                    }
                }
                return freeSeats;
            }

            static void Main()
            {
                List<Seat> seats = new List<Seat>();
                seats.Add(new Seat(1, true));
                seats.Add(new Seat(2, false));
                seats.Add(new Seat(3, true));
                seats.Add(new Seat(4, false));

                List<Seat> freeSeats = GetFreeSeats(seats);

                if (freeSeats.Count == 0)
                {
                    Console.WriteLine("Няма свободни мест");
                }
                else
                {
                    foreach (Seat seat in freeSeats)
                    {
                        Console.WriteLine("Свободно място:" + seat.Number);
                    }
                }
            }
        }
    
}
