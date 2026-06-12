
namespace ConsoleApp11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Cinema cinema = new Cinema();

            cinema.Open();

            StandardTicket t1 = new StandardTicket
            {
                Id = 1,
                MovieName = "Inception",
                Seat = "A5",
                Price = 80
            };

            VIPTicket t2 = new VIPTicket
            {
                Id = 2,
                MovieName = "Avengers",
                LoungeAccess = true,
                Fee = 50,
                Price = 200
            };

            IMAXTicket t3 = new IMAXTicket
            {
                Id = 3,
                MovieName = "Dune",
                Is3D = true,
                Price = 130
            };

            t1.Book();
            t2.Book();
            t3.Book();

            cinema.AddTicket(t1);
            cinema.AddTicket(t2);
            cinema.AddTicket(t3);

            cinema.PrintAllTickets();

            Console.WriteLine("\n--- Clone Test ---");

            VIPTicket clone = (VIPTicket)t2.Clone();

            clone.Id = 4;
            clone.MovieName = "Interstellar";

            Console.Write("Original : ");
            t2.Print();

            Console.Write("Clone : ");
            clone.Print();

            Console.WriteLine("\n--- After Cancellation ---");

            t1.Cancel();
            t1.Print();

            Console.WriteLine("\n--- BookingHelper.PrintAll ---");

            IPrintable[] printableTickets = { t1, t2, t3 };

            BookingHelper.PrintAll(printableTickets);

            cinema.Close();
        }
    }
    }

