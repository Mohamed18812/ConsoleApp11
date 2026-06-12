

namespace ConsoleApp11
{
    using System;

    public class StandardTicket : Ticket
    {
        public string Seat { get; set; }

        public override void Print()
        {
            Console.WriteLine(
                $"[Ticket #{Id}] {MovieName} | Standard | Seat: {Seat} | Price: {Price} | After Tax: {PriceAfterTax()} | Booked: {(IsBooked ? "Yes" : "No")}"
            );
        }

        public override object Clone()
        {
            return new StandardTicket
            {
                Id = Id,
                MovieName = MovieName,
                Price = Price,
                Seat = Seat
            };
        }
    }



}
    
