namespace Movie_API.Models
{
    public class Movie
    {
        public int MovieId { get; set; }

        public string? Title { get; set; }

        public string? Genre { get; set; }

        public int Duration { get; set; }

        public string? Language { get; set; }

        public string? PosterUrl { get; set; }

        // Navigation Property
        public ICollection<Showtime>? Showtimes { get; set; }
    }
}
