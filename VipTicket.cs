using System;
using System.Collections.Generic;
using System.Text;

namespace Tickets.Models
{
    public class VIPTicket : Ticket
    {
        public decimal surcharge = 1.5m;
        public override decimal GetPrice(Ticket ticket)
        {
            return 25m * surcharge;
        }
    }
}
