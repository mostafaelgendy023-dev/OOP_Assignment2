using System.Net.Sockets;

static void Main()
{
    Cinema cinema = new Cinema();

    for (int i = 0; i < 3; i++)
    {
        Console.Write("Enter Movie Name: ");
        string name = Console.ReadLine();

        Console.Write("Enter Ticket Type (0 Standard, 1 VIP, 2 IMAX): ");
        TicketType type = (TicketType)int.Parse(Console.ReadLine());

        Console.Write("Enter Seat Row: ");
        char row = char.Parse(Console.ReadLine().ToUpper());

        Console.Write("Enter Seat Number: ");
        int number = int.Parse(Console.ReadLine());

        Console.Write("Enter Price: ");
        double price = double.Parse(Console.ReadLine());

        Ticket t = new Ticket
        {
            MovieName = name,
            Type = type,
            Seat = new SeatLocation(row, number),
            Price = price
        };

        cinema.AddTicket(t);
    }

    // Print Tickets
    for (int i = 0; i < 3; i++)
    {
        var t = cinema[i];
        Console.WriteLine($"{t.TicketId} | {t.MovieName} | {t.Type} | {t.Seat} | {t.Price} | {t.PriceAfterTax}");
    }

    Console.Write("Search For Movie: ");
    string search = Console.ReadLine();

    var found = cinema.GetMovie(search);

    Console.WriteLine(found == null ? "Not Found" : $"Found {found.MovieName}");

    Console.WriteLine($"Total Tickets Sold: {Ticket.GetTotalTicketsSold()}");

    Console.WriteLine(BookingHelper.GenerateBookingReference());
    Console.WriteLine(BookingHelper.GenerateBookingReference());

    double discount = BookingHelper.CalcGroupDiscount(5, 80);
    Console.WriteLine($"Group Discount: {discount}");
}