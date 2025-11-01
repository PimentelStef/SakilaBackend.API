using System.ComponentModel.DataAnnotations;

namespace SakilaBackend.API.DTOs
{
    public class CategoryDto
    {
        public byte? CategoryId { get; set; }

        [Required]
        [MaxLength(25)]
        public string Name { get; set; } = string.Empty;

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;
    }
}