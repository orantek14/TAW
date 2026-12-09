using System;
using System.Collections.Generic;
using System.Text;

namespace Tickets.Models
{
    public class Ticket
    {
        public string Owner { get; set; } = "";

        public virtual decimal GetPrice(Ticket ticket)
        {
            return 25m;
        }
        public override string ToString()
        {
            return $"{Owner}: {GetPrice(this):F2} zł";
        }
    }
}
