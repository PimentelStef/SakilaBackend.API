using System.ComponentModel.DataAnnotations;

namespace SakilaBackend.API.DTOs
{
    public class CustomerDto
    {
        public int? CustomerId { get; set; }

        [Required]
        public int StoreId { get; set; }

        [Required]
        [MaxLength(45)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [MaxLength(45)]
        public string LastName { get; set; } = string.Empty;

        [EmailAddress]
        [MaxLength(50)]
        public string? Email { get; set; }

        [Required]
        public bool Active { get; set; } = true;

        [Required]
        public DateTime CreateDate { get; set; } = DateTime.UtcNow;

        [Required]
        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;
    }
}