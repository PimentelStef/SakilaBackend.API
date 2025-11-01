using System.ComponentModel.DataAnnotations;

namespace SakilaBackend.API.DTOs
{
    public class FilmDto
    {
        public int? FilmId { get; set; }

        [Required]
        [MaxLength(255)]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        [MaxLength(4)]
        public string? ReleaseYear { get; set; }

        [Required]
        public byte LanguageId { get; set; }

        public byte? OriginalLanguageId { get; set; }

        [Required]
        public byte RentalDuration { get; set; }

        [Required]
        [Range(0.01, 999.99)]
        public decimal RentalRate { get; set; }

        public short? Length { get; set; }

        [Required]
        [Range(0.01, 999.99)]
        public decimal ReplacementCost { get; set; }

        [MaxLength(10)]
        public string? Rating { get; set; }

        [MaxLength(255)]
        public string? SpecialFeatures { get; set; }

        [Required]
        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

        [Required]
        public byte CategoryId { get; set; } // simple category link
    }
}