using MovieTicketBookingSystem.Interface;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace MovieTicketBookingSystem
{
    class ImaxTicket : Ticket
    {
        public bool Is3D { get; set; }

        public ImaxTicket(string movie, decimal price, bool is3d)
            : base(movie, price)
        {
            Is3D = is3d;
        }

        public override void Print()
        {
            Console.WriteLine($"[Ticket #{TicketNumber}] {MovieName} | IMAX | 3D: {Is3D} | Price: {Price} | After Tax: {PriceAfterTax} | Booked: {(IsBooked ? "Yes" : "No")}");
        }

        public override object Clone()
        {
            return new ImaxTicket(MovieName, Price, Is3D);
        }
    }
}
