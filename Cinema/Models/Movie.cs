namespace Cinema.Models
{
    public class Movie
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public double Price { get; set; }
        public bool Status { get; set; }
        public DateTime ReleaseDate { get; set; }
        public string MainImage { get; set; } = string.Empty;
        public List<SubImages>? subImages { get; set; }
        public Category? Category { get; set; }
        public Cinema? Cinema { get; set; }
        public List<Actor>? Actors { get; set; }
    }
}
