using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;

namespace Tickets.Models
{
    public class SeniorTicket : Ticket
    {
        public override decimal GetPrice(Ticket ticket)
        {
            return 12m;
        }
    }
}
