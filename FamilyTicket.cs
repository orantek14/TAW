sing System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;

namespace Tickets.Models
{
    public class FamilyTicket : Ticket
    {
        public int People { get; set; }
        public override decimal GetPrice(Ticket ticket)
        {
            return 18m * People;
        }
    }
}
