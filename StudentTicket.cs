using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;

namespace Tickets.Models
{
    internal class StudentTicket : Ticket
    {
        public override decimal GetPrice(Ticket ticket)
        {
            return 15m;
        }
    }
}
