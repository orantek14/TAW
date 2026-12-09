using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using Tickets.Models;

namespace Tickets.Services
{
    public class PriceCalculator
    {
       
        private List<Ticket> _tickets = new List<Ticket>();
        public PriceCalculator(List<Ticket> tickets)
        {
            _tickets = tickets;
        }
        public decimal GetTotal()
        {
            decimal total = 0m;
            foreach (Ticket ticket in _tickets)
            {
                total += ticket.GetPrice(ticket);
            }
            return total;
        }
        public override string ToString()
        {
            return $"Razem: {GetTotal():F2} zł";
        }
    }
}
