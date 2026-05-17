namespace Movie_API.Models
{
    public class User
    {
        public int UserId { get; set; }

        public string? Name { get; set; }

        public string? Email { get; set; }

        public string? PasswordHash { get; set; }

        public string? Role { get; set; }

        public decimal CreditBalance { get; set; }

        public ICollection<Booking>? Bookings { get; set; }
    }
}
