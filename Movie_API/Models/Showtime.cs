namespace Movie_API.Models
{
    public class Showtime
    {
        public int ShowtimeId { get; set; }

        public int MovieId { get; set; }

        public DateTime ShowDate { get; set; }

        public TimeSpan StartTime { get; set; }

        public string? HallName { get; set; }

        public decimal TicketPrice { get; set; }

        // Navigation Property
        public Movie? Movie { get; set; }

        public ICollection<Booking>? Bookings { get; set; }

        public ICollection<TicketDetail>? TicketDetails { get; set; }
    }
}
