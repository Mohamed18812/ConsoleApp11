
namespace ConsoleApp11
{
    using System;

    public class VIPTicket : Ticket
    {
        public bool LoungeAccess { get; set; }
        public double Fee { get; set; }

        public override void Print()
        {
            Console.WriteLine(
                $"[Ticket #{Id}] {MovieName} | VIP | Lounge: {LoungeAccess} | Fee: {Fee} | Price: {Price} | After Tax: {PriceAfterTax()} | Booked: {(IsBooked ? "Yes" : "No")}"
            );
        }

        public override object Clone()
        {
            return new VIPTicket
            {
                Id = Id,
                MovieName = MovieName,
                Price = Price,
                LoungeAccess = LoungeAccess,
                Fee = Fee
            };
        }
    }

}
