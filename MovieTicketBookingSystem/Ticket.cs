using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieTicketBookingSystem.Interface
{
    abstract class Ticket : IPrintable, IBookable, ICloneable
    {
        private static int counter = 1;

        public int TicketNumber { get; private set; }
        public string MovieName { get; set; }
        public decimal Price { get; set; }

        public bool IsBooked { get; private set; }

        public Ticket(string movie, decimal price)
        {
            TicketNumber = counter++;
            MovieName = movie;
            Price = price;
        }

        public decimal PriceAfterTax => Price * 1.14m;

        public bool Book()
        {
            if (IsBooked) return false;
            IsBooked = true;
            return true;
        }

        public bool Cancel()
        {
            if (!IsBooked) return false;
            IsBooked = false;
            return true;
        }

        public abstract void Print();

        public abstract object Clone();
    }
}
