
namespace ConsoleApp11
{
    using System;
    using System.Collections.Generic;

    public class Cinema
    {
        private List<Ticket> tickets = new List<Ticket>();

        public void Open()
        {
            Console.WriteLine("=== Cinema Opened ===");
        }

        public void Close()
        {
            Console.WriteLine("=== Cinema Closed ===");
        }

        public void AddTicket(Ticket ticket)
        {
            tickets.Add(ticket);
        }

        public void PrintAllTickets()
        {
            Console.WriteLine("\n--- All Tickets ---");

            foreach (Ticket ticket in tickets)
            {
                ticket.Print();
            }
        }
    }
}
