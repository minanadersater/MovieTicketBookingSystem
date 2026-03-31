using MovieTicketBookingSystem.Interface;

namespace MovieTicketBookingSystem
{
    class Program
    {
        static void Main()
        {
            Cinema cinema = new Cinema();
            cinema.Open();

            var t1 = new StandardTicket ("Inception", 80, "A5");
            var t2 = new VipTicket("Avengers", 200, true, 50);
            var t3 = new ImaxTicket("Dune", 130, true);

            t1.Book();
            t2.Book();
            t3.Book();

            cinema.AddTicket(t1);
            cinema.AddTicket(t2);
            cinema.AddTicket(t3);

            cinema.PrintAllTickets();

            Console.WriteLine("\n--- Clone Test ---");

            VipTicket clone = (VipTicket)t2.Clone();
            clone.MovieName = "Interstellar";

            Console.Write("Original : ");
            t2.Print();

            Console.Write("Clone    : ");
            clone.Print();

            Console.WriteLine("\n--- After Cancellation ---");
            t1.Cancel();
            t1.Print();

            BookingHelper.PrintAll(new IPrintable[] { t1, t2, t3 });

            cinema.Close();
        }
    }
}
