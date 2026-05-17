namespace Movie_API.DTOs
{
    public class BookingRequestDto
    {
        public int UserId { get; set; }

        public int ShowtimeId { get; set; }

        public List<SeatDto> Seats { get; set; }
    }
}
