
namespace ConsoleApp11
{
    using System;

    public abstract class Ticket : IPrintable, IBookable, ICloneable
    {
        public int Id { get; set; }
        public string MovieName { get; set; }
        public double Price { get; set; }
        public bool IsBooked { get; set; }

        public bool Book()
        {
            if (IsBooked)
                return false;

            IsBooked = true;
            return true;
        }

        public bool Cancel()
        {
            if (!IsBooked)
                return false;

            IsBooked = false;
            return true;
        }

        public double PriceAfterTax()
        {
            return Price * 1.14;
        }

        public abstract void Print();

        public abstract object Clone();
    }
}
