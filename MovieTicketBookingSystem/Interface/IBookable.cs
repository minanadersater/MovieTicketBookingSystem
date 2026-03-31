using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieTicketBookingSystem.Interface
{
    interface IBookable
    {
        bool Book();
        bool Cancel();
        bool IsBooked { get; }
    }
}
