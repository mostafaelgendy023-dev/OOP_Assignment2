using System.Net.Sockets;

public class Ticket
{
    private string movieName;
    private double price;

    public TicketType Type { get; set; }
    public SeatLocation Seat { get; set; }

    public string MovieName
    {
        get => movieName;
        set
        {
            if (!string.IsNullOrEmpty(value))
                movieName = value;
        }
    }

    public double Price
    {
        get => price;
        set
        {
            if (value > 0)
                price = value;
        }
    }

    public double PriceAfterTax => Price * 1.14;

    private static int ticketCounter = 0;
    public int TicketId { get; }

    public Ticket()
    {
        ticketCounter++;
        TicketId = ticketCounter;
    }

    public static int GetTotalTicketsSold()
    {
        return ticketCounter;
    }
}