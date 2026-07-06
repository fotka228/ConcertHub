namespace ConcertHub.Models
{
    public class BookingViewModel
    {
        public string TicketType { get; set; } = string.Empty;
        public int Quantity { get; set; } = 1;
        public string CustomerEmail { get; set; } = string.Empty;
    }
}