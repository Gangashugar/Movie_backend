namespace Movie_API.Models
{
    public class Booking
    {
        public int BookingId { get; set; }

        public int UserId { get; set; }

        public int ShowtimeId { get; set; }

        public string? BookingReference { get; set; }

        public decimal TotalAmount { get; set; }

        public DateTime BookingTime { get; set; }

        // Navigation Properties
        public User? User { get; set; }

        public Showtime? Showtime { get; set; }

        public ICollection<TicketDetail>? TicketDetails { get; set; }
    }
}
