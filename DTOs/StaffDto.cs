using System.ComponentModel.DataAnnotations;

namespace SakilaBackend.API.DTOs
{
    public class StaffDto
    {
        public int? StaffId { get; set; }

        [Required]
        [MaxLength(45)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [MaxLength(45)]
        public string LastName { get; set; } = string.Empty;

        [MaxLength(50)]
        [EmailAddress]
        public string? Email { get; set; }

        [Required]
        public int StoreId { get; set; }

        [Required]
        public bool Active { get; set; } = true;

        [Required]
        [MaxLength(16)]
        public string Username { get; set; } = string.Empty;

        [MaxLength(40)]
        public string? Password { get; set; }

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;
    }
}