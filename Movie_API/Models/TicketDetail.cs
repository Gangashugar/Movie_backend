namespace Movie_API.Models
{
    public class TicketDetail
    {
        public int TicketDetailId { get; set; }

        public int BookingId { get; set; }

        public int ShowtimeId { get; set; }

        public string? RowNumber { get; set; }

        public int SeatNumber { get; set; }

        public decimal Price { get; set; }

        // Navigation Properties
        public Booking? Booking { get; set; }

        public Showtime? Showtime { get; set; }
    }
}
