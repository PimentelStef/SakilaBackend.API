namespace SakilaBackend.API.Models
{
    public class Category
    {
        public int CategoryId { get; set; }
        public string Name { get; set; }
        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

        // Navigation
        public ICollection<FilmCategory>? FilmCategories { get; set; }
    }
}