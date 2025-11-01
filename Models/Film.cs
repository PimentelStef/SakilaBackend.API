namespace SakilaBackend.API.Models
{
    public class Film
    {
        public int FilmId { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
        public string? ReleaseYear { get; set; }
        public byte LanguageId { get; set; }
        public byte? OriginalLanguageId { get; set; }
        public byte RentalDuration { get; set; }
        public decimal RentalRate { get; set; }
        public short? Length { get; set; }
        public decimal ReplacementCost { get; set; }
        public string? Rating { get; set; }
        public string? SpecialFeatures { get; set; }
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
        public DateTime LastUpdate { get; set; }

        public ICollection<FilmActor>? FilmActors { get; set; }
        public ICollection<FilmCategory>? FilmCategories { get; set; }
    }
}