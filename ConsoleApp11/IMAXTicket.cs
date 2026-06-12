
namespace ConsoleApp11
{
    using System;

    public class IMAXTicket : Ticket
    {
        public bool Is3D { get; set; }

        public override void Print()
        {
            Console.WriteLine(
                $"[Ticket #{Id}] {MovieName} | IMAX | 3D: {Is3D} | Price: {Price} | After Tax: {PriceAfterTax()} | Booked: {(IsBooked ? "Yes" : "No")}"
            );
        }

        public override object Clone()
        {
            return new IMAXTicket
            {
                Id = Id,
                MovieName = MovieName,
                Price = Price,
                Is3D = Is3D
            };
        }
    }
}
