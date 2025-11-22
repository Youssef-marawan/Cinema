namespace Cinema.Models
{
    public class SubImages
    {
        public int Id { get; set; }
        public List<String>? Image { get; set; }
        public Movie? Movie { get; set; }
    }
}
