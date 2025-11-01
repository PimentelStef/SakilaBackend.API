using System.ComponentModel.DataAnnotations;

namespace SakilaBackend.API.DTOs
{
    public class UpdateFilmRequestDto
    {
        [Required, MaxLength(255)]
        public string Title { get; set; }

        [MaxLength(1000)]
        public string? Description { get; set; }

        [Required]
        public int ReleaseYear { get; set; }

        [Required]
        public int CategoryId { get; set; }
    }
}
