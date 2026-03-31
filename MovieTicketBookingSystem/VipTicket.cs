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
    class VipTicket : Ticket
    {
        public bool LoungeAccess { get; set; }
        public decimal ExtraFee { get; set; }

        public VipTicket(string movie, decimal price, bool lounge, decimal fee)
            : base(movie, price)
        {
            LoungeAccess = lounge;
            ExtraFee = fee;
        }

        public override void Print()
        {
            Console.WriteLine($"[Ticket #{TicketNumber}] {MovieName} | VIP | Lounge: {LoungeAccess} | Fee: {ExtraFee} | Price: {Price} | After Tax: {PriceAfterTax} | Booked: {(IsBooked ? "Yes" : "No")}");
        }

        public override object Clone()
        {
            return new VipTicket(MovieName, Price, LoungeAccess, ExtraFee);
        }
    }
}
