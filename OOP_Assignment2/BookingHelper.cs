public static class BookingHelper
{
    private static int referenceCounter = 0;

    public static double CalcGroupDiscount(int numTickets, double pricePerTicket)
    {
        double total = numTickets * pricePerTicket;
        if (numTickets >= 5)
            total *= 0.90;
        return total;
    }

    public static string GenerateBookingReference()
    {
        referenceCounter++;
        return $"BK-{referenceCounter}";
    }
}