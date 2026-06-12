

namespace ConsoleApp11
{
    public static class BookingHelper
    {
        public static void PrintAll(IPrintable[] items)
        {
            foreach (IPrintable item in items)
            {
                item.Print();
            }
        }
    }
}
